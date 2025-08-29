import { useState, useEffect } from 'react';

interface DashboardStatistics {
  // User Statistics
  totalUsers: number;
  activeUsers: number;
  newUsersThisMonth: number;
  userGrowthPercentage: number;

  // Order Statistics
  totalOrders: number;
  pendingOrders: number;
  completedOrders: number;
  cancelledOrders: number;
  returnedOrders: number;
  ordersThisMonth: number;
  orderGrowthPercentage: number;

  // Product Statistics
  totalProducts: number;
  activeProducts: number;
  inactiveProducts: number;
  lowStockProducts: number;
  outOfStockProducts: number;
  featuredProducts: number;

  // Revenue Statistics
  totalRevenue: number;
  revenueThisMonth: number;
  revenueLastMonth: number;
  revenueGrowthPercentage: number;
  averageOrderValue: number;

  // Top Performers
  topSellingProducts: Array<{
    id: number;
    name: string;
    sold: number;
    revenue: number;
  }>;

  // Recent Activities
  recentOrders: Array<{
    id: number;
    customerName: string;
    total: number;
    status: string;
    date: string;
  }>;

  // Monthly Data for Charts
  monthlyRevenue: Array<{
    month: string;
    revenue: number;
    orders: number;
  }>;

  // Category Performance
  categoryStats: Array<{
    id: number;
    name: string;
    products: number;
    revenue: number;
    orders: number;
  }>;

  // Customer Segments
  customerSegments: {
    newCustomers: number;
    returningCustomers: number;
    vipCustomers: number;
  };

  // Inventory Alerts
  inventoryAlerts: Array<{
    productId: number;
    productName: string;
    currentStock: number;
    threshold: number;
    status: 'low' | 'out';
  }>;

  // Performance Metrics
  conversionRate: number;
  cartAbandonmentRate: number;
  customerSatisfactionScore: number;
  averageDeliveryDays: number;
}

export const useStatistics = () => {
  const [statistics, setStatistics] = useState<DashboardStatistics | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchStatistics = async (): Promise<DashboardStatistics> => {
    try {
      // Mock data with realistic calculations - replace with actual API calls
      const mockData: DashboardStatistics = {
        // User Statistics
        totalUsers: 12458,
        activeUsers: 8934,
        newUsersThisMonth: 1247,
        userGrowthPercentage: 15.8,

        // Order Statistics
        totalOrders: 34567,
        pendingOrders: 234,
        completedOrders: 32189,
        cancelledOrders: 1876,
        returnedOrders: 268,
        ordersThisMonth: 2456,
        orderGrowthPercentage: 12.3,

        // Product Statistics
        totalProducts: 892,
        activeProducts: 834,
        inactiveProducts: 58,
        lowStockProducts: 45,
        outOfStockProducts: 12,
        featuredProducts: 67,

        // Revenue Statistics
        totalRevenue: 256789000, // ₹2.56 Crores
        revenueThisMonth: 18450000, // ₹18.45 Lakhs
        revenueLastMonth: 16230000, // ₹16.23 Lakhs
        revenueGrowthPercentage: 13.7,
        averageOrderValue: 7425, // ₹7,425

        // Top Selling Products
        topSellingProducts: [
          {
            id: 1,
            name: 'iPhone 15 Pro Max',
            sold: 1567,
            revenue: 24999830
          },
          {
            id: 2,
            name: 'Samsung Galaxy S24 Ultra',
            sold: 2034,
            revenue: 27459660
          },
          {
            id: 3,
            name: 'MacBook Pro 14-inch M3',
            sold: 789,
            revenue: 15772110
          },
          {
            id: 4,
            name: 'OnePlus 12',
            sold: 1245,
            revenue: 8719275
          },
          {
            id: 5,
            name: 'iPad Air M2',
            sold: 934,
            revenue: 5870660
          }
        ],

        // Recent Orders
        recentOrders: [
          {
            id: 10245,
            customerName: 'Rajesh Kumar',
            total: 45999,
            status: 'Processing',
            date: '2024-01-16T14:30:00Z'
          },
          {
            id: 10244,
            customerName: 'Priya Sharma',
            total: 78999,
            status: 'Shipped',
            date: '2024-01-16T13:45:00Z'
          },
          {
            id: 10243,
            customerName: 'Amit Patel',
            total: 134999,
            status: 'Delivered',
            date: '2024-01-16T12:20:00Z'
          },
          {
            id: 10242,
            customerName: 'Neha Singh',
            total: 23999,
            status: 'Pending',
            date: '2024-01-16T11:15:00Z'
          },
          {
            id: 10241,
            customerName: 'Vikram Mehta',
            total: 67999,
            status: 'Confirmed',
            date: '2024-01-16T10:30:00Z'
          }
        ],

        // Monthly Revenue Data (last 12 months)
        monthlyRevenue: [
          { month: 'Jan 2023', revenue: 14500000, orders: 1950 },
          { month: 'Feb 2023', revenue: 16200000, orders: 2180 },
          { month: 'Mar 2023', revenue: 18750000, orders: 2525 },
          { month: 'Apr 2023', revenue: 17300000, orders: 2330 },
          { month: 'May 2023', revenue: 19800000, orders: 2670 },
          { month: 'Jun 2023', revenue: 21200000, orders: 2850 },
          { month: 'Jul 2023', revenue: 20100000, orders: 2710 },
          { month: 'Aug 2023', revenue: 22500000, orders: 3030 },
          { month: 'Sep 2023', revenue: 19900000, orders: 2680 },
          { month: 'Oct 2023', revenue: 21800000, orders: 2940 },
          { month: 'Nov 2023', revenue: 25300000, orders: 3410 },
          { month: 'Dec 2023', revenue: 28900000, orders: 3890 },
          { month: 'Jan 2024', revenue: 18450000, orders: 2456 } // Current month
        ],

        // Category Performance
        categoryStats: [
          {
            id: 1,
            name: 'Smartphones',
            products: 234,
            revenue: 89450000,
            orders: 12045
          },
          {
            id: 2,
            name: 'Laptops',
            products: 156,
            revenue: 67320000,
            orders: 3367
          },
          {
            id: 3,
            name: 'Tablets',
            products: 89,
            revenue: 34560000,
            orders: 5934
          },
          {
            id: 4,
            name: 'Headphones',
            products: 267,
            revenue: 23780000,
            orders: 9512
          },
          {
            id: 5,
            name: 'Smart Watches',
            products: 134,
            revenue: 41679000,
            orders: 7709
          }
        ],

        // Customer Segments
        customerSegments: {
          newCustomers: 3456, // Customers with 1 order
          returningCustomers: 7892, // Customers with 2-5 orders
          vipCustomers: 1110 // Customers with 6+ orders
        },

        // Inventory Alerts
        inventoryAlerts: [
          {
            productId: 23,
            productName: 'Samsung Galaxy S24 Ultra 256GB',
            currentStock: 5,
            threshold: 10,
            status: 'low'
          },
          {
            productId: 45,
            productName: 'iPhone 15 Pro 128GB',
            currentStock: 8,
            threshold: 15,
            status: 'low'
          },
          {
            productId: 67,
            productName: 'OnePlus Buds Pro 2',
            currentStock: 0,
            threshold: 20,
            status: 'out'
          },
          {
            productId: 89,
            productName: 'MacBook Air M2 13-inch',
            currentStock: 3,
            threshold: 8,
            status: 'low'
          },
          {
            productId: 112,
            productName: 'iPad Pro 11-inch M4',
            currentStock: 6,
            threshold: 12,
            status: 'low'
          }
        ],

        // Performance Metrics
        conversionRate: 3.8, // Percentage of visitors who make a purchase
        cartAbandonmentRate: 68.5, // Percentage of carts abandoned
        customerSatisfactionScore: 4.6, // Out of 5
        averageDeliveryDays: 3.2 // Average days for delivery
      };

      return mockData;
    } catch (error) {
      console.error('Error calculating statistics:', error);
      throw new Error('Failed to fetch statistics');
    }
  };

  const refreshStatistics = async () => {
    setLoading(true);
    setError(null);

    try {
      const stats = await fetchStatistics();
      setStatistics(stats);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'An unknown error occurred');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    refreshStatistics();
  }, []);

  // Helper functions for calculations
  const calculateGrowthPercentage = (current: number, previous: number): number => {
    if (previous === 0) return 0;
    return Number(((current - previous) / previous * 100).toFixed(1));
  };

  const formatCurrency = (amount: number): string => {
    return new Intl.NumberFormat('en-IN', {
      style: 'currency',
      currency: 'INR',
      minimumFractionDigits: 0,
      maximumFractionDigits: 0
    }).format(amount);
  };

  const formatNumber = (num: number): string => {
    return new Intl.NumberFormat('en-IN').format(num);
  };

  const getGrowthIndicator = (percentage: number) => {
    if (percentage > 0) return { icon: '↗️', color: 'text-green-600', text: 'Increase' };
    if (percentage < 0) return { icon: '↘️', color: 'text-red-600', text: 'Decrease' };
    return { icon: '➡️', color: 'text-gray-600', text: 'No Change' };
  };

  // Calculate derived statistics
  const getDerivedStats = (stats: DashboardStatistics) => {
    const pendingOrdersPercentage = (stats.pendingOrders / stats.totalOrders * 100).toFixed(1);
    const completionRate = (stats.completedOrders / stats.totalOrders * 100).toFixed(1);
    const returnRate = (stats.returnedOrders / stats.completedOrders * 100).toFixed(1);
    const activeUserPercentage = (stats.activeUsers / stats.totalUsers * 100).toFixed(1);
    const lowStockPercentage = (stats.lowStockProducts / stats.totalProducts * 100).toFixed(1);

    return {
      pendingOrdersPercentage,
      completionRate,
      returnRate,
      activeUserPercentage,
      lowStockPercentage
    };
  };

  return {
    statistics,
    loading,
    error,
    refreshStatistics,
    formatCurrency,
    formatNumber,
    getGrowthIndicator,
    calculateGrowthPercentage,
    getDerivedStats: statistics ? getDerivedStats(statistics) : null
  };
};