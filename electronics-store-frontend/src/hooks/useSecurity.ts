import { useState, useEffect, useCallback } from 'react';
import DOMPurify from 'dompurify';

// Rate limiting hook
export const useRateLimit = (maxRequests: number = 10, windowMs: number = 60000) => {
  const [requestCount, setRequestCount] = useState(0);
  const [windowStart, setWindowStart] = useState(Date.now());

  const checkRateLimit = useCallback(() => {
    const now = Date.now();
    
    // Reset window if expired
    if (now - windowStart > windowMs) {
      setWindowStart(now);
      setRequestCount(0);
      return true;
    }

    // Check if rate limit exceeded
    if (requestCount >= maxRequests) {
      return false;
    }

    setRequestCount(prev => prev + 1);
    return true;
  }, [maxRequests, windowMs, requestCount, windowStart]);

  return { checkRateLimit, isLimitExceeded: requestCount >= maxRequests };
};

// Input sanitization hook
export const useInputSanitizer = () => {
  const sanitizeHtml = useCallback((dirty: string): string => {
    return DOMPurify.sanitize(dirty, { 
      ALLOWED_TAGS: [], 
      ALLOWED_ATTR: [] 
    });
  }, []);

  const sanitizeInput = useCallback((input: string): string => {
    // Remove potential XSS patterns
    return input
      .replace(/<script\b[^<]*(?:(?!<\/script>)<[^<]*)*<\/script>/gi, '')
      .replace(/javascript:/gi, '')
      .replace(/on\w+\s*=\s*"[^"]*"/gi, '')
      .replace(/on\w+\s*=\s*'[^']*'/gi, '')
      .trim();
  }, []);

  const validateEmail = useCallback((email: string): boolean => {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  }, []);

  const validatePassword = useCallback((password: string): { isValid: boolean; errors: string[] } => {
    const errors: string[] = [];
    
    if (password.length < 8) {
      errors.push('Password must be at least 8 characters long');
    }
    if (!/[A-Z]/.test(password)) {
      errors.push('Password must contain at least one uppercase letter');
    }
    if (!/[a-z]/.test(password)) {
      errors.push('Password must contain at least one lowercase letter');
    }
    if (!/\d/.test(password)) {
      errors.push('Password must contain at least one number');
    }
    if (!/[!@#$%^&*(),.?":{}|<>]/.test(password)) {
      errors.push('Password must contain at least one special character');
    }

    return { isValid: errors.length === 0, errors };
  }, []);

  return {
    sanitizeHtml,
    sanitizeInput,
    validateEmail,
    validatePassword
  };
};

// CSRF Token management
export const useCSRF = () => {
  const [csrfToken, setCSRFToken] = useState<string | null>(null);

  useEffect(() => {
    // Get CSRF token from meta tag or API
    const token = document.querySelector('meta[name="csrf-token"]')?.getAttribute('content');
    if (token) {
      setCSRFToken(token);
    } else {
      // Generate a client-side token for demonstration
      const generatedToken = generateCSRFToken();
      setCSRFToken(generatedToken);
    }
  }, []);

  const generateCSRFToken = (): string => {
    return Array.from(crypto.getRandomValues(new Uint8Array(32)))
      .map(b => b.toString(16).padStart(2, '0'))
      .join('');
  };

  const getCSRFHeaders = () => ({
    'X-CSRF-Token': csrfToken || '',
    'Content-Type': 'application/json'
  });

  return { csrfToken, getCSRFHeaders };
};

// Session management with security
export const useSecureSession = () => {
  const [sessionValid, setSessionValid] = useState(true);
  const [lastActivity, setLastActivity] = useState(Date.now());

  const SESSION_TIMEOUT = 30 * 60 * 1000; // 30 minutes

  useEffect(() => {
    const checkSession = () => {
      const now = Date.now();
      if (now - lastActivity > SESSION_TIMEOUT) {
        setSessionValid(false);
        // Clear tokens and redirect to login
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        window.location.href = '/login';
      }
    };

    const interval = setInterval(checkSession, 60000); // Check every minute
    
    // Track user activity
    const handleActivity = () => {
      setLastActivity(Date.now());
    };

    window.addEventListener('mousedown', handleActivity);
    window.addEventListener('keydown', handleActivity);
    window.addEventListener('scroll', handleActivity);

    return () => {
      clearInterval(interval);
      window.removeEventListener('mousedown', handleActivity);
      window.removeEventListener('keydown', handleActivity);
      window.removeEventListener('scroll', handleActivity);
    };
  }, [lastActivity]);

  return { sessionValid, updateActivity: () => setLastActivity(Date.now()) };
};

// Content Security Policy helper
export const useCSP = () => {
  useEffect(() => {
    // Set CSP headers programmatically if not set by server
    const meta = document.createElement('meta');
    meta.httpEquiv = 'Content-Security-Policy';
    meta.content = `
      default-src 'self';
      script-src 'self' 'unsafe-inline' https://cdn.tailwindcss.com https://cdn.jsdelivr.net;
      style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net;
      img-src 'self' data: https:;
      connect-src 'self' https://api.example.com;
      font-src 'self' https://cdn.jsdelivr.net;
      object-src 'none';
      base-uri 'self';
      form-action 'self';
    `.replace(/\s+/g, ' ').trim();
    
    document.head.appendChild(meta);

    return () => {
      document.head.removeChild(meta);
    };
  }, []);
};

// Input validation schemas
export const ValidationSchemas = {
  user: {
    email: (value: string) => {
      if (!value) return 'Email is required';
      if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) return 'Invalid email format';
      return null;
    },
    password: (value: string) => {
      if (!value) return 'Password is required';
      if (value.length < 8) return 'Password must be at least 8 characters';
      if (!/[A-Z]/.test(value)) return 'Password must contain uppercase letter';
      if (!/[a-z]/.test(value)) return 'Password must contain lowercase letter';
      if (!/\d/.test(value)) return 'Password must contain number';
      return null;
    },
    name: (value: string) => {
      if (!value) return 'Name is required';
      if (value.length < 2) return 'Name must be at least 2 characters';
      if (!/^[a-zA-Z\s]+$/.test(value)) return 'Name must contain only letters and spaces';
      return null;
    }
  },
  product: {
    name: (value: string) => {
      if (!value) return 'Product name is required';
      if (value.length < 3) return 'Product name must be at least 3 characters';
      return null;
    },
    price: (value: number) => {
      if (!value || value <= 0) return 'Price must be greater than 0';
      if (value > 10000000) return 'Price cannot exceed ₹1,00,00,000';
      return null;
    },
    stock: (value: number) => {
      if (value < 0) return 'Stock cannot be negative';
      if (value > 100000) return 'Stock cannot exceed 1,00,000';
      return null;
    }
  }
};