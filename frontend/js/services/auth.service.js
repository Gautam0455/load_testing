(function () {
  'use strict';

  angular.module('webosphereApp').factory('AuthService', ['$http', '$location', 'APP_CONFIG',
    function ($http, $location, APP_CONFIG) {
      var baseUrl = APP_CONFIG.apiUrl + '/auth';
      var currentUser = readStoredUser();

      function readStoredUser() {
        try {
          var raw = localStorage.getItem(APP_CONFIG.userKey);
          return raw ? JSON.parse(raw) : null;
        } catch (e) {
          return null;
        }
      }

      function persist(res) {
        localStorage.setItem(APP_CONFIG.tokenKey, res.token);
        localStorage.setItem(APP_CONFIG.userKey, JSON.stringify(res.user));
        currentUser = res.user;
      }

      function clearLocal() {
        localStorage.removeItem(APP_CONFIG.tokenKey);
        localStorage.removeItem(APP_CONFIG.userKey);
        currentUser = null;
      }

      return {
        getUser: function () {
          if (!currentUser) currentUser = readStoredUser();
          return currentUser;
        },
        getToken: function () {
          return localStorage.getItem(APP_CONFIG.tokenKey);
        },
        isAuthenticated: function () {
          return !!(localStorage.getItem(APP_CONFIG.tokenKey) && this.getUser());
        },
        login: function (email, password) {
          return $http.post(baseUrl + '/login', { email: email, password: password }, { withCredentials: true })
            .then(function (r) { persist(r.data); return r.data; });
        },
        register: function (payload) {
          return $http.post(baseUrl + '/register', payload, { withCredentials: true })
            .then(function (r) { persist(r.data); return r.data; });
        },
        logout: function () {
          return $http.post(baseUrl + '/logout', {}, { withCredentials: true })
            .finally(function () {
              clearLocal();
              $location.path('/login');
            });
        },
        logoutAll: function () {
          return $http.post(baseUrl + '/logout-all', {}, { withCredentials: true })
            .finally(function () {
              clearLocal();
              $location.path('/login');
            });
        },
        getSessions: function () {
          return $http.get(baseUrl + '/sessions', { withCredentials: true }).then(function (r) { return r.data; });
        }
      };
    }
  ]);
})();
