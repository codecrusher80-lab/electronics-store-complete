import React, { createContext, useContext, ReactNode } from 'react';
import { useCSRF, useSecureSession, useCSP } from '../../hooks/useSecurity';

interface SecurityContextType {
  csrfToken: string | null;
  getCSRFHeaders: () => Record<string, string>;
  sessionValid: boolean;
  updateActivity: () => void;
}

const SecurityContext = createContext<SecurityContextType | undefined>(undefined);

export const useSecurityContext = (): SecurityContextType => {
  const context = useContext(SecurityContext);
  if (!context) {
    throw new Error('useSecurityContext must be used within SecurityProvider');
  }
  return context;
};

interface SecurityProviderProps {
  children: ReactNode;
}

export const SecurityProvider: React.FC<SecurityProviderProps> = ({ children }) => {
  const { csrfToken, getCSRFHeaders } = useCSRF();
  const { sessionValid, updateActivity } = useSecureSession();
  
  // Initialize CSP
  useCSP();

  const value: SecurityContextType = {
    csrfToken,
    getCSRFHeaders,
    sessionValid,
    updateActivity
  };

  return (
    <SecurityContext.Provider value={value}>
      {children}
    </SecurityContext.Provider>
  );
};