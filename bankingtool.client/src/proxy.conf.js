const gatewayTarget = 'https://localhost:7213';
const webServerTarget = 'https://localhost:7113';

const PROXY_CONFIG = [
  {
    context: ['/api'],
    target: gatewayTarget,
    secure: false
  },
  {
    context: ['/AppSettings', '/weatherforecast'],
    target: webServerTarget,
    secure: false
  }
]

module.exports = PROXY_CONFIG;
