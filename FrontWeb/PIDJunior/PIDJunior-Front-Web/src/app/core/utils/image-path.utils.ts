import { environment } from '@env/environment';

export function getImageUrl(imagePath: string) {
  if (imagePath.startsWith('/uploads/')) {
    return environment.apiUrl + imagePath;
  }

  if (imagePath.startsWith('http://') || imagePath.startsWith('https://')) {
    return imagePath;
  }

  return 'images/placeholder/no-image.png';
}
