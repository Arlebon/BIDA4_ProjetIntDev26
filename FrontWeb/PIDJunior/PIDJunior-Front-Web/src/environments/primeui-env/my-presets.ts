import { definePreset } from '@primeuix/themes';
import Aura from '@primeuix/themes/aura';

export const MyPreset = definePreset(Aura, {
  semantic: {
    primary: {
      50: '#FCE8E8',
      100: '#F8CCCC',
      200: '#F0A0A0',
      300: '#E87575',
      400: '#DC4848',
      500: '#C62828',
      600: '#A92121',
      700: '#8E1B1B',
      800: '#701515',
      900: '#521010',
      950: '#300909',
    },
    colorScheme: {
      light: {
        surface: {
          0: '#FFFFFF',
          50: '#F7F3EA',
          100: '#EEE7DC',
          200: '#DDD4CC',
          300: '#C8BDB4',
          400: '#A99C94',
          500: '#8B7E77',
          600: '#6E625D',
          700: '#554B48',
          800: '#3D3635',
          900: '#292425',
          950: '#171415',
        },
      },
      dark: {
        surface: {
          0: '#FFFFFF',
          50: '#F4EBDD',
          100: '#DDD4CC',
          200: '#AAA3A0',
          300: '#827C7B',
          400: '#625D61',
          500: '#4A464C',
          600: '#353238',
          700: '#29262D',
          800: '#252327',
          900: '#1B1B20',
          950: '#111111',
        },
      },
    },
  },
});
