import React from 'react';
import { Link } from 'react-router-dom';

const UnauthorizedPage: React.FC = () => {
  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-50">
      <div className="max-w-md w-full text-center">
        <div className="mb-8">
          <div className="text-6xl mb-4">🔒</div>
          <h1 className="text-3xl font-bold text-gray-700 mb-4">Access Denied</h1>
          <p className="text-gray-500 mb-8">
            You don't have permission to access this page. Please contact an administrator if you believe this is an error.
          </p>
        </div>
        
        <div className="space-y-4">
          <Link
            to="/"
            className="inline-block bg-blue-600 text-white px-6 py-3 rounded-lg hover:bg-blue-700 transition-colors"
          >
            Go Home
          </Link>
          <div className="flex justify-center space-x-4 text-sm">
            <Link to="/login" className="text-blue-600 hover:underline">
              Login
            </Link>
            <Link to="/products" className="text-blue-600 hover:underline">
              Browse Products
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
};

export default UnauthorizedPage;