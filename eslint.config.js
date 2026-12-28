import love from 'eslint-config-love'
import prettier from 'eslint-plugin-prettier/recommended'
import { defineConfig } from 'eslint/config'

export default defineConfig(
  { ignores: ['.tools/**', '**/bin/**', '**/obj/**', 'dist/**', 'src/web/components/arc/**'] },
  { ...love, files: ['**/*.ts', '**/*.tsx'] },
  prettier,
  {
    files: ['**/*.ts', '**/*.tsx'],
    rules: {
      'max-lines': ['error', 100],
      '@typescript-eslint/no-magic-numbers': ['error', { ignore: [0, 1, 2] }],
    },
  },
  {
    files: ['tests/**', 'src/shared/exam-blueprints.ts', 'src/shared/schedule-card.ts'],
    rules: { '@typescript-eslint/no-magic-numbers': 'off' },
  },
)
