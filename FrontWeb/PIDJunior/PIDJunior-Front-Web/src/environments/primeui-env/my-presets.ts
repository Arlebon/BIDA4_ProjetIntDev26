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
    surface: {
      0: '#F5F5F5',
      50: '#DEDEDE',
      100: '#C2C2C2',
      200: '#858585',
      300: '#666666',
      400: '#424242',
      500: '#333333',
      600: '#303030',
      700: '#242424',
      800: '#1A1A1A',
      900: '#121212',
      950: '#0A0A0A',
    },
    text: {
      color: '{surface.200}',
      hoverColor: '{surface.0}',
      mutedColor: '{surface.100}',
      hoverMutedColor: '{surface.50}',
    },
    formField: {
      background: '{surface.400}',
      color: '{surface.200}',
      placeholderColor: '{surface.200}',
    },
  },
  components: {
    datatable: {
      bodyCell: {
        borderColor: '{surface.200}',
      },
    },
    button: {
      root: {
        primary: {
          color: '{surface.100}',
        },
      },
    },
  },
});
