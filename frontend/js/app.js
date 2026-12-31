(function () {
  'use strict';

  var app = angular.module('webosphereApp', ['ngRoute']);

  app.constant('APP_CONFIG', window.WEBOSPHERE_CONFIG);
  app.constant('MODULE_CONFIGS', window.MODULE_CONFIGS);

  // Auth HTTP Interceptor (dual Bearer token + HttpOnly cookie credentials)
  app.factory('authInterceptor', ['$q', '$location', 'APP_CONFIG', function ($q, $location, APP_CONFIG) {
    return {
      request: function (config) {
        if (config.url && config.url.indexOf(APP_CONFIG.apiUrl) === 0) {
          config.withCredentials = true;
          var token = localStorage.getItem(APP_CONFIG.tokenKey);
          if (token) {
            config.headers = config.headers || {};
            config.headers.Authorization = 'Bearer ' + token;
          }
        }
        return config;
      },
      responseError: function (rejection) {
        if (rejection && rejection.status === 401) {
          var path = $location.path();
          if (path !== '/login' && path !== '/register') {
            localStorage.removeItem(APP_CONFIG.tokenKey);
            localStorage.removeItem(APP_CONFIG.userKey);
            $location.path('/login');
          }
        }
        return $q.reject(rejection);
      }
    };
  }]);

  app.config(['$routeProvider', '$httpProvider', '$locationProvider',
    function ($routeProvider, $httpProvider, $locationProvider) {
      $httpProvider.interceptors.push('authInterceptor');
      $locationProvider.hashPrefix('');

      $routeProvider
        .when('/login', {
          templateUrl: 'views/login.html',
          controller: 'LoginController',
          controllerAs: 'vm',
          isPublic: true,
          title: 'Sign In'
        })
        .when('/register', {
          templateUrl: 'views/register.html',
          controller: 'RegisterController',
          controllerAs: 'vm',
          isPublic: true,
          title: 'Create Account'
        })
        .when('/dashboard', {
          templateUrl: 'views/dashboard.html',
          controller: 'DashboardController',
          controllerAs: 'vm',
          title: 'Dashboard'
        })
        .when('/search', {
          templateUrl: 'views/search.html',
          controller: 'SearchController',
          controllerAs: 'vm',
          title: 'Global Search'
        })
        .when('/reports', {
          templateUrl: 'views/reports.html',
          controller: 'ReportsController',
          controllerAs: 'vm',
          title: 'Reports'
        })
        .when('/files', {
          templateUrl: 'views/files.html',
          controller: 'FilesController',
          controllerAs: 'vm',
          title: 'Documents & Files'
        })
        .when('/integrations', {
          templateUrl: 'views/integrations.html',
          controller: 'IntegrationsController',
          controllerAs: 'vm',
          title: 'Integrations'
        })
        .when('/sessions', {
          templateUrl: 'views/sessions.html',
          controller: 'SessionsController',
          controllerAs: 'vm',
          title: 'Active Sessions'
        })
        .when('/users',       crudRoute('users', 'Users'))
        .when('/departments', crudRoute('departments', 'Departments'))
        .when('/employees',   crudRoute('employees', 'Employees'))
        .when('/categories',  crudRoute('categories', 'Categories'))
        .when('/suppliers',   crudRoute('suppliers', 'Suppliers'))
        .when('/products',    crudRoute('products', 'Products'))
        .when('/customers',   crudRoute('customers', 'Customers'))
        .when('/orders',      crudRoute('orders', 'Orders'))
        .when('/invoices',    crudRoute('invoices', 'Invoices'))
        .when('/tickets',     crudRoute('tickets', 'Support Tickets'))
        .otherwise({ redirectTo: '/dashboard' });

      function crudRoute(key, title) {
        return {
          templateUrl: 'views/crud.html',
          controller: 'CrudController',
          controllerAs: 'vm',
          moduleKey: key,
          title: title
        };
      }
    }
  ]);

  app.run(['$rootScope', '$location', 'AuthService', function ($rootScope, $location, AuthService) {
    $rootScope.$on('$routeChangeStart', function (event, next) {
      var isPublic = next && next.$$route && next.$$route.isPublic;
      var loggedIn = AuthService.isAuthenticated();

      if (!isPublic && !loggedIn) {
        event.preventDefault();
        $location.path('/login');
      } else if (isPublic && loggedIn) {
        event.preventDefault();
        $location.path('/dashboard');
      }
    });

    $rootScope.$on('$routeChangeSuccess', function (event, current) {
      var title = (current && current.$$route && current.$$route.title) || 'Dashboard';
      $rootScope.currentTitle = title;
      $rootScope.isAuthPage = !!(current && current.$$route && current.$$route.isPublic);
      document.title = title + ' — Webosphere';
    });
  }]);

  // Helper filter for badge CSS classes
  app.filter('badgeClass', function () {
    return function (value) {
      var v = String(value || '').toLowerCase();
      if (['active', 'paid', 'delivered', 'resolved', 'success', 'healthy', 'admin'].indexOf(v) >= 0) return 'badge-success';
      if (['pending', 'partial', 'processing', 'in progress', 'medium', 'low stock', 'on leave', 'manager', 'reorder needed'].indexOf(v) >= 0) return 'badge-warning';
      if (['inactive', 'overdue', 'unpaid', 'cancelled', 'out of stock', 'high', 'notfound', 'error'].indexOf(v) >= 0) return 'badge-danger';
      if (['shipped', 'open', 'new', 'enterprise', 'staff', 'uploaded'].indexOf(v) >= 0) return 'badge-info';
      return 'badge-neutral';
    };
  });

  app.filter('formatBytes', function () {
    return function (bytes) {
      var n = Number(bytes || 0);
      if (n < 1024) return n + ' B';
      if (n < 1024 * 1024) return (n / 1024).toFixed(1) + ' KB';
      return (n / (1024 * 1024)).toFixed(2) + ' MB';
    };
  });
})();
