import { defineConfig } from 'orval';

export default defineConfig({
  ballast: {
    input: 'http://localhost:5247/openapi/v1.json',
    output: {
      target: 'src/app/core/api/ballast.ts',
      schemas: 'src/app/core/api/model',
      client: 'angular',
      mode: 'single',
    },
  },
});
