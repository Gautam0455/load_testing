(function () {
  'use strict';

  angular.module('webosphereApp').controller('LoginController', ['$location', 'AuthService', 'ApiService', 'ToastService',
    function ($location, AuthService, ApiService, ToastService) {
      var vm = this;
      vm.form = { email: '', password: '' };
      vm.loading = false;
      vm.error = '';

      vm.submit = function () {
        vm.error = '';
        if (!vm.form.email || !vm.form.password) {
          vm.error = 'Please enter both email and password.';
          return;
        }
        vm.loading = true;
        AuthService.login(vm.form.email, vm.form.password)
          .then(function (res) {
            ToastService.success('Welcome back, ' + res.user.fullName + '!');
            $location.path('/dashboard');
          })
          .catch(function (err) {
            vm.error = ApiService.extractError(err);
          })
          .finally(function () {
            vm.loading = false;
          });
      };
    }
  ]);

  angular.module('webosphereApp').controller('RegisterController', ['$location', 'AuthService', 'ApiService', 'ToastService',
    function ($location, AuthService, ApiService, ToastService) {
      var vm = this;
      vm.form = { fullName: '', email: '', phone: '', password: '' };
      vm.loading = false;
      vm.error = '';

      vm.submit = function () {
        vm.error = '';
        if (!vm.form.fullName || !vm.form.email || !vm.form.password) {
          vm.error = 'Full name, email, and password are required.';
          return;
        }
        if (vm.form.password.length < 6) {
          vm.error = 'Password must be at least 6 characters.';
          return;
        }
        vm.loading = true;
        AuthService.register(vm.form)
          .then(function (res) {
            ToastService.success('Account created! Welcome, ' + res.user.fullName + '.');
            $location.path('/dashboard');
          })
          .catch(function (err) {
            vm.error = ApiService.extractError(err);
          })
          .finally(function () {
            vm.loading = false;
          });
      };
    }
  ]);
})();
