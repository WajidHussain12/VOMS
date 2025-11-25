/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    './Views/**/*.cshtml',
    './Pages/**/*.cshtml',
    './Areas/**/*.cshtml',        // ? Areas support added
    './wwwroot/js/**/*.js'
  ],
  theme: {
    extend: {},
  },
  plugins: [],
}
