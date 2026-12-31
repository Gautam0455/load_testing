(function () {
  'use strict';

  angular.module('webosphereApp').factory('ToastService', ['$timeout', function ($timeout) {
    var toasts = [];
    var seq = 1;

    function push(type, message) {
      var item = { id: seq++, type: type, message: message };
      toasts.push(item);
      $timeout(function () { remove(item.id); }, 4000);
    }

    function remove(id) {
      for (var i = toasts.length - 1; i >= 0; i--) {
        if (toasts[i].id === id) toasts.splice(i, 1);
      }
    }

    return {
      list: function () { return toasts; },
      success: function (msg) { push('success', msg); },
      error: function (msg) { push('error', msg); },
      info: function (msg) { push('info', msg); },
      remove: remove
    };
  }]);
})();
