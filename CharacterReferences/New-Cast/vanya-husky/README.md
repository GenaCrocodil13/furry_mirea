# Ваня — предварительный образ хаски

Набор из 6 отдельных PNG для Hunyuan 3D reconstruction. Создан встроенным image_gen 8 октября 2026 года. Выбор хаски предварительный: пользователь подтвердил общую фурри-тематику, но не назначал Ване конкретное животное.

Лицо почти человеческое, без длинной морды: сохранены овальное лицо, короткий человеческий нос, открытые глаза, тёмно-каштановая объёмная чёлка. Фурри-черты — уши хаски, серо-белая шерсть на шее и кистях, один пушистый хвост. Костюм по фотографиям: чёрная пушистая толстовка на молнии, широкие тёмные потёртые джинсы и белые кроссовки. A-поза, светлый серый студийный фон.

## Файлы и ракурсы

| Файл | Вид |
| --- | --- |
| husky-front.png | Спереди |
| husky-45-left.png | 45° со стороны левого бока персонажа; нос вправо на изображении |
| husky-45-right.png | 45° со стороны правого бока персонажа; нос влево на изображении |
| husky-left.png | Левый профиль; нос вправо |
| husky-right.png | Правый профиль; нос влево |
| husky-back.png | Сзади |

## Входные референсы

Фотографии пользователя 4 и 5:
- C:/Users/aleks/AppData/Local/Temp/codex-clipboard-568c8844-827d-476d-b190-4c826e6d4ef4.png
- C:/Users/aleks/AppData/Local/Temp/codex-clipboard-e7374d95-5241-4da7-8f8c-012affaeea1d.png

Front создан по обеим фотографиям. Все остальные изображения созданы отдельными вызовами image_gen с husky-front.png как единственным референсом. Не коллаж. Оригиналы сохранены в .codex/generated_images.

## Проверка

Все шесть изображений осмотрены через view_image: полный рост, уши/хвост/обувь не обрезаны; одежда и лицо согласованы; у профилей и трёхчетвертных видов правильное направление; вид сзади не показывает лицо. Это изображения для создания модели, готовая 3D-модель на данном этапе не создавалась.

## Точные промпты

### front

Оригинал: C:/Users/aleks/.codex/generated_images/01a11ae9-bb7f-7133-9043-9311ad586bee/exec-e729135a-d939-4494-bf44-ff63afbb8777.png

```text
Use case: stylized-concept
Asset type: individual full-body character reference for Hunyuan 3D reconstruction, FRONT view.
Input images: Image 1 and Image 2 are identity and clothing reference photographs of the same person Vanya; preserve his recognizable oval face, facial proportions, eyebrows, short human nose, and dense dark chestnut hairstyle with voluminous fringe.
Primary request: Create one polished semi-realistic 3D game-character studio render of Vanya as a subtle humanoid husky furry character. He has an almost entirely human face with natural skin, open eyes and a neutral relaxed closed mouth; NO long canine muzzle. Two gray-and-white husky ears emerge from the dark chestnut hair, gray-and-white soft fur at the temples, neck and hands, and exactly one fluffy gray-and-white husky tail behind the hips. Human body and walking on two legs.
Clothing must follow both photos: black fluffy zip-up hoodie with hood resting behind neck, wide dark charcoal jeans with subtle gray faded areas, simple white low-top sneakers. No changes or added accessories.
Scene/backdrop: seamless light-gray studio background and floor.
Composition/framing: exactly one character, full body centered, front facing directly toward camera, neutral symmetric A-pose with straight relaxed arms about 20 degrees away from the torso, relaxed open hands, feet shoulder-width apart. Entire ears, shoes and tail visible with generous margins. Long-lens near-orthographic full-body camera at mid-height.
Lighting/mood: even soft studio light, minimal shadow, crisp sharp materials.
Constraints: identity recognizable from source photos; human face and short human nose; preserve exact hairstyle and outfit; one tail; uncut full body; no collage, no multiple views, no props, no microphone, no instruments, no text, no labels, no watermark.
```

### 45-left

Оригинал: C:/Users/aleks/.codex/generated_images/01a11ae9-bb7f-7133-9043-9311ad586bee/exec-3ec25a85-8131-4434-960a-f742103d7c46.png

```text
Use case: identity-preserve
Asset type: Hunyuan 3D reconstruction reference image, separate 45-degree LEFT-side view.
Input image 1: canonical FRONT render of Vanya-husky, exact identity, body, outfit, hairstyle, ears, fur, tail, and A-pose reference.
Primary request: Show this EXACT SAME character in the EXACT SAME neutral A-pose, but rotate the camera around him to a 45-degree view of his anatomical LEFT side. His nose MUST point toward the RIGHT side of the image. His face remains visible in three-quarter view. Turn the ENTIRE body together: face, shoulders, torso, hips and feet all consistent with the same 45-degree rotation; no independent head turn.
Preserve the front reference: recognizable almost human oval face with human short nose, open eyes, relaxed closed mouth, expressive dark eyebrows; dense dark-chestnut hair with voluminous fringe; two gray-white husky ears, gray-white fur at neck/temples/hands and exactly one gray-white fluffy tail. Black fluffy zip-up hoodie with rear hood, wide dark-charcoal faded jeans, simple white low-top sneakers.
Scene/backdrop: same seamless light-gray studio backdrop and floor, same even soft illumination and sharp textures.
Composition/framing: exactly one character, full body including all ears, shoes and tail with generous margin; long-lens near-orthographic camera at mid-height. Arms remain 20 degrees away from torso, feet shoulder-width apart. No collage or labels.
Constraints: only camera viewpoint changes; do not redesign identity, anatomy, pose, clothes or tail. No long canine muzzle, no props, no microphone, no instruments, no text, no watermark.
```

### 45-right

Оригинал: C:/Users/aleks/.codex/generated_images/01a11ae9-bb7f-7133-9043-9311ad586bee/exec-3ff3fee7-bcf2-463f-b0c7-ad2ad902a690.png

```text
Use case: identity-preserve
Asset type: Hunyuan 3D reconstruction reference image, separate 45-degree RIGHT-side view.
Input image 1: canonical FRONT render of Vanya-husky, exact identity, body, outfit, hairstyle, ears, fur, tail, and A-pose reference.
Primary request: Show this EXACT SAME character in the EXACT SAME neutral A-pose, but rotate the camera around him to a 45-degree view of his anatomical RIGHT side. His nose MUST point toward the LEFT side of the image. His face remains visible in three-quarter view. Turn the ENTIRE body together: face, shoulders, torso, hips and feet all consistent with the same 45-degree rotation; no independent head turn.
Preserve the front reference: recognizable almost human oval face with human short nose, open eyes, relaxed closed mouth, expressive dark eyebrows; dense dark-chestnut hair with voluminous fringe; two gray-white husky ears, gray-white fur at neck/temples/hands and exactly one gray-white fluffy tail. Black fluffy zip-up hoodie with rear hood, wide dark-charcoal faded jeans, simple white low-top sneakers.
Scene/backdrop: same seamless light-gray studio backdrop and floor, same even soft illumination and sharp textures.
Composition/framing: exactly one character, full body including all ears, shoes and tail with generous margin; long-lens near-orthographic camera at mid-height. Arms remain 20 degrees away from torso, feet shoulder-width apart. No collage or labels.
Constraints: only camera viewpoint changes; do not redesign identity, anatomy, pose, clothes or tail. No long canine muzzle, no props, no microphone, no instruments, no text, no watermark.
```

### left

Оригинал: C:/Users/aleks/.codex/generated_images/01a11ae9-bb7f-7133-9043-9311ad586bee/exec-913f7fbd-61f0-4e43-967b-79ae0943d50c.png

```text
Use case: identity-preserve
Asset type: Hunyuan 3D reconstruction reference image, one separate LEFT view.
Input image 1: canonical FRONT render of Vanya-husky, exact identity, body, outfit, hairstyle, ears, fur, tail and A-pose reference.
Primary request: Show this EXACT SAME character in the EXACT SAME neutral A-pose, changing only the camera viewpoint to a strict 90-degree profile of his anatomical LEFT side. His nose MUST point toward the RIGHT side of the image. The camera sees the LEFT face cheek and the left ear; almost no far eye should be visible. His shoulders, torso, hips and both feet are also exactly in side profile. Turn the ENTIRE body consistently relative to the camera; no independent head turn.
Preserve the front reference: recognizable almost human oval face with short human nose, open eyes and neutral expression; dense dark-chestnut voluminous hair; two gray-white husky ears, gray-white soft fur at temples/neck/hands, exactly one gray-white fluffy husky tail. Black fluffy zip-up hoodie, hood behind neck, wide dark-charcoal jeans with subtle gray faded areas, simple white low-top sneakers. Tail must remain the same single tail.
Scene/backdrop: same seamless light-gray studio background and floor, even soft light, minimal shadow, sharp textures.
Composition/framing: exactly one centered character, entire full body including complete ears, shoes and tail, generous margins, long-lens near-orthographic camera at mid-height. Preserve neutral A-pose: both arms 20 degrees out from torso, relaxed open hands, feet shoulder-width apart; natural occlusion is allowed in profile.
Constraints: only viewpoint changes; keep identity, body proportions, hairstyle, clothing, pose and tail design. No long canine muzzle, no props, no microphone, no instruments, no labels, no collage, no text, no watermark.
```

### right

Оригинал: C:/Users/aleks/.codex/generated_images/01a11ae9-bb7f-7133-9043-9311ad586bee/exec-871be040-d6e5-440c-9eaa-063c0109b5f8.png

```text
Use case: identity-preserve
Asset type: Hunyuan 3D reconstruction reference image, one separate RIGHT view.
Input image 1: canonical FRONT render of Vanya-husky, exact identity, body, outfit, hairstyle, ears, fur, tail and A-pose reference.
Primary request: Show this EXACT SAME character in the EXACT SAME neutral A-pose, changing only the camera viewpoint to a strict 90-degree profile of his anatomical RIGHT side. His nose MUST point toward the LEFT side of the image. The camera sees the RIGHT face cheek and the right ear; almost no far eye should be visible. His shoulders, torso, hips and both feet are also exactly in side profile. Turn the ENTIRE body consistently relative to the camera; no independent head turn.
Preserve the front reference: recognizable almost human oval face with short human nose, open eyes and neutral expression; dense dark-chestnut voluminous hair; two gray-white husky ears, gray-white soft fur at temples/neck/hands, exactly one gray-white fluffy husky tail. Black fluffy zip-up hoodie, hood behind neck, wide dark-charcoal jeans with subtle gray faded areas, simple white low-top sneakers. Tail must remain the same single tail.
Scene/backdrop: same seamless light-gray studio background and floor, even soft light, minimal shadow, sharp textures.
Composition/framing: exactly one centered character, entire full body including complete ears, shoes and tail, generous margins, long-lens near-orthographic camera at mid-height. Preserve neutral A-pose: both arms 20 degrees out from torso, relaxed open hands, feet shoulder-width apart; natural occlusion is allowed in profile.
Constraints: only viewpoint changes; keep identity, body proportions, hairstyle, clothing, pose and tail design. No long canine muzzle, no props, no microphone, no instruments, no labels, no collage, no text, no watermark.
```

### back

Оригинал: C:/Users/aleks/.codex/generated_images/01a11ae9-bb7f-7133-9043-9311ad586bee/exec-b4d0a328-edd9-4268-b080-d4dd3d72cfaf.png

```text
Use case: identity-preserve
Asset type: Hunyuan 3D reconstruction reference image, one separate BACK view.
Input image 1: canonical FRONT render of Vanya-husky, exact identity, body, outfit, hairstyle, ears, fur, tail and A-pose reference.
Primary request: Show this EXACT SAME character in the EXACT SAME neutral A-pose, changing only the camera viewpoint to a strict 180-degree REAR view, directly behind the character. The camera sees the backs of his head, ears, hoodie, trousers, hands and shoes. His FACE and chest zipper are NOT visible; do not turn the head. The hoodie hood rests against the upper back. Exactly one tail is attached at the rear waist and hangs behind the hips. Turn the ENTIRE body consistently relative to the camera; no independent head turn.
Preserve the front reference: recognizable almost human oval face with short human nose, open eyes and neutral expression; dense dark-chestnut voluminous hair; two gray-white husky ears, gray-white soft fur at temples/neck/hands, exactly one gray-white fluffy husky tail. Black fluffy zip-up hoodie, hood behind neck, wide dark-charcoal jeans with subtle gray faded areas, simple white low-top sneakers. Tail must remain the same single tail.
Scene/backdrop: same seamless light-gray studio background and floor, even soft light, minimal shadow, sharp textures.
Composition/framing: exactly one centered character, entire full body including complete ears, shoes and tail, generous margins, long-lens near-orthographic camera at mid-height. Preserve neutral A-pose: both arms 20 degrees out from torso, relaxed open hands, feet shoulder-width apart; natural occlusion is allowed in profile.
Constraints: only viewpoint changes; keep identity, body proportions, hairstyle, clothing, pose and tail design. No long canine muzzle, no props, no microphone, no instruments, no labels, no collage, no text, no watermark.
```


