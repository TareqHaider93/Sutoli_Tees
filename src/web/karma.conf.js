// Karma configuration. The `npm test` script pins --browsers=ChromeHeadlessNoSandbox, so
// that launcher must exist here or the suite cannot start.
//
// --no-sandbox is a container requirement, not a development convenience: the browser runs
// inside the test image as a non-root user and the sandbox cannot be initialised there.

module.exports = function (config) {
  config.set({
    basePath: '',
    frameworks: ['jasmine', '@angular-devkit/build-angular'],
    plugins: [
      require('karma-jasmine'),
      require('karma-chrome-launcher'),
      require('karma-jasmine-html-reporter'),
      require('karma-coverage'),
      require('@angular-devkit/build-angular/plugins/karma'),
    ],
    client: {
      jasmine: {},
      clearContext: false,
    },
    jasmineHtmlReporter: {
      suppressAll: true,
    },
    coverageReporter: {
      // Flat, so lcov.info lands at src/web/coverage/lcov.info — the exact path
      // sonar-project.properties reads. A nested per-project folder would leave SonarQube
      // with no front-end coverage and no error to explain it.
      dir: require('path').join(__dirname, './coverage'),
      subdir: '.',
      reporters: [{ type: 'html' }, { type: 'text-summary' }, { type: 'lcovonly' }],
    },
    reporters: ['progress', 'kjhtml'],
    customLaunchers: {
      ChromeHeadlessNoSandbox: {
        base: 'ChromeHeadless',
        flags: ['--no-sandbox', '--disable-gpu', '--disable-dev-shm-usage'],
      },
    },
    browsers: ['ChromeHeadlessNoSandbox'],
    restartOnFileChange: true,
  });
};
