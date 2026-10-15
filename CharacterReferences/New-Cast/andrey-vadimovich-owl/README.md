# Андрей Вадимович — белый филин-ангел

Шесть отдельных фотографий в полный рост для Hunyuan. Созданы встроенным ImageGen. Первые две фотографии пользователя — основные референсы лица и длинных волос; третья использована как дополнительный референс очков и пропорций лица.

Фурри-вид выбран предварительно: почти человеческое лицо, белые перьевые пучки, лёгкий пух на шее и кистях, одна пара белых крыльев за спиной. Очки сохранены со второго фото. Светлая одежда и обувь придуманы для ангельского образа. Отдельный нимб в референсы не включён.

## Файлы

| Файл | Ракурс |
| --- | --- |
| owl-front.png | Спереди |
| owl-45-left.png | Камера слева, 45°; нос вправо в кадре |
| owl-45-right.png | Камера справа, 45°; нос влево в кадре |
| owl-left.png | Профиль, камера слева; нос вправо |
| owl-right.png | Профиль, камера справа; нос влево |
| owl-back.png | Со спины |

Left/right обозначают положение камеры слева/справа от фронтального вида. Верхний и нижний виды не входят в набор.

## Исходные фотографии

1. C:/Users/aleks/AppData/Local/Temp/codex-clipboard-e8302198-2833-42d7-bc2a-d836f08895f5.png
2. C:/Users/aleks/AppData/Local/Temp/codex-clipboard-e8e62808-3a55-4db0-a819-35ad73dcf92e.png
3. C:/Users/aleks/AppData/Local/Temp/codex-clipboard-c421cf4f-d801-479e-924d-300b608478e4.png

## Промпты

Встроенный ImageGen; `transparent_background: false`. Для первого вида использованы все три фотографии; для пяти остальных — выбранный `owl-front.png`.

### front

```text
Use case: identity-preserve.
Asset type: ONE full-body FRONT studio reference photograph for image-to-3D reconstruction of a university horror game character.
Input images: Image 1 and Image 2 are the primary facial identity and hairstyle references of Andrey Vadimovich; Image 3 is supporting reference for his thin rectangular black glasses and facial proportions. Reconstruct his recognizable face from the first two references, the third must not override their longer hairstyle.
Subject: Andrey Vadimovich as a white eagle-owl-themed furry angel, an upright adult masculine humanoid. Preserve a recognizable almost-HUMAN face, natural human nose and mouth, pale skin, dark eyebrows, medium-length wavy brown hair parted to one side and falling around the ears. Thin black rectangular glasses as in Image 2; eyes OPEN and visible through clear lenses, calm gentle neutral expression, mouth CLOSED. No animal muzzle, no beak. Two small white owl feather ear tufts emerge naturally above the sides of the hair; subtle soft white down along temples, neck and wrists. Human-shaped hands with five fingers, plantigrade human legs. Exactly one symmetrical pair of compact realistic white feathered angel wings attached anatomically behind the shoulder blades, mostly folded downward, wing tips reaching just above knee height; wings remain visible behind both sides of the torso, no huge outstretched wings, no extra limbs or extra tails.
Clothing: simple cream-white unzipped hooded jacket over a light gray crewneck T-shirt, straight pale-gray trousers, white-gray low-top sneakers. Sleeves fully cover arms except hands. Practical contemporary student outfit, fully clothed, no robe, no props. The jacket has small natural wing openings in the back.
Composition: STRICT FRONT view, face and body directly forward, neutral relaxed A-pose with arms 20 degrees away from body and straight relaxed fingers, legs straight and feet slightly separated. Entire head, feather tufts, wings, hands and shoes inside the picture with comfortable margins. One centered character only, portrait composition, eye-level long-lens minimal-perspective camera.
Lighting/background: even soft studio lighting, light neutral gray seamless background and floor, faint contact shadow, sharp photoreal skin, hair, feathers and fabric textures. This is a realistic studio PHOTO, not an illustration or cartoon.
Constraints: No halo or floating accessories in this modeling reference, no glow, no text, no watermark, no collage, no multiple views, no environment or people from the reference photos. Keep the distinctive HUMAN facial proportions and brown hair from the first and second photos. Exactly two normal arms, two legs and one pair of wings.
```

### 45-left

```text
Use case: identity-preserve.
Asset type: ONE full-body modeling reference studio PHOTO of the SAME white owl furry angel character.
Primary request: change ONLY viewing angle to 45-degree three-quarter view from his ANATOMICAL LEFT. His human nose and front of chest point diagonally toward the RIGHT EDGE OF THE IMAGE. See the left cheek and left shoulder nearest camera, both eyes partly visible. Whole posed body rotates together, no independent head turn.
Input image: the attached selected FRONT photo is authoritative for facial identity, hairstyle, costume, body proportions, wing shape and size, neutral pose, lighting and background. Do not redesign the character.
Invariants: exact same almost-HUMAN face with human nose and mouth, medium wavy brown side-parted hair, thin black rectangular clear-lens glasses, OPEN eyes when visible, gentle CLOSED-mouth expression, two white feather tufts above the hair, subtle white down at neck and wrists. Exactly two human-like arms with five-finger hands and two straight plantigrade legs. The wings are an additional SINGLE PAIR behind the shoulder blades, distinct from the human arms; realistic white feathers, same folded downward shape with tips ending near knees as in reference. Do not add extra wings or a tail.
Same cream-white open zipped hoodie, light-gray crewneck T-shirt, straight pale-gray trousers and white-gray low-top sneakers. Keep same relaxed neutral standing pose and the existing separation of feet and hands; head, torso, pelvis, arms and feet turn together. No gesturing, no flying.
Composition: one person, entire feather tufts, all wings, hands and both feet visible with margins, portrait full-body photo, minimal perspective, same camera height. Light gray seamless studio background and floor, soft even lighting and faint contact shadow, realistic skin, feathers, hair and cloth textures.
Constraints: no halo, floating objects, text, watermark, labels, collage, second person or scene. Anatomically plausible wing attachments behind body. Do not mirror asymmetrical features or costume. Only the camera's view changes.
```

### 45-right

```text
Use case: identity-preserve.
Asset type: ONE full-body modeling reference studio PHOTO of the SAME white owl furry angel character.
Primary request: change ONLY viewing angle to 45-degree three-quarter view from his ANATOMICAL RIGHT. His human nose and front of chest point diagonally toward the LEFT EDGE OF THE IMAGE. See right cheek and right shoulder nearest camera, both eyes partly visible. Whole posed body rotates together, no independent head turn.
Input image: the attached selected FRONT photo is authoritative for facial identity, hairstyle, costume, body proportions, wing shape and size, neutral pose, lighting and background. Do not redesign the character.
Invariants: exact same almost-HUMAN face with human nose and mouth, medium wavy brown side-parted hair, thin black rectangular clear-lens glasses, OPEN eyes when visible, gentle CLOSED-mouth expression, two white feather tufts above the hair, subtle white down at neck and wrists. Exactly two human-like arms with five-finger hands and two straight plantigrade legs. The wings are an additional SINGLE PAIR behind the shoulder blades, distinct from the human arms; realistic white feathers, same folded downward shape with tips ending near knees as in reference. Do not add extra wings or a tail.
Same cream-white open zipped hoodie, light-gray crewneck T-shirt, straight pale-gray trousers and white-gray low-top sneakers. Keep same relaxed neutral standing pose and the existing separation of feet and hands; head, torso, pelvis, arms and feet turn together. No gesturing, no flying.
Composition: one person, entire feather tufts, all wings, hands and both feet visible with margins, portrait full-body photo, minimal perspective, same camera height. Light gray seamless studio background and floor, soft even lighting and faint contact shadow, realistic skin, feathers, hair and cloth textures.
Constraints: no halo, floating objects, text, watermark, labels, collage, second person or scene. Anatomically plausible wing attachments behind body. Do not mirror asymmetrical features or costume. Only the camera's view changes.
```

### left

```text
Use case: identity-preserve.
Asset type: ONE full-body modeling reference studio PHOTO of the SAME white owl furry angel character.
Primary request: change ONLY viewing angle to STRICT 90-degree LEFT PROFILE, nose pointing toward the RIGHT EDGE OF THE IMAGE. Only the left eye and left cheek visible, near left shoulder, torso and both shoe toes point horizontally RIGHT. No three-quarter rotation and no head turn toward the camera.
Input image: the attached selected FRONT photo is authoritative for facial identity, hairstyle, costume, body proportions, wing shape and size, neutral pose, lighting and background. Do not redesign the character.
Invariants: exact same almost-HUMAN face with human nose and mouth, medium wavy brown side-parted hair, thin black rectangular clear-lens glasses, OPEN eyes when visible, gentle CLOSED-mouth expression, two white feather tufts above the hair, subtle white down at neck and wrists. Exactly two human-like arms with five-finger hands and two straight plantigrade legs. The wings are an additional SINGLE PAIR behind the shoulder blades, distinct from the human arms; realistic white feathers, same folded downward shape with tips ending near knees as in reference. Do not add extra wings or a tail.
Same cream-white open zipped hoodie, light-gray crewneck T-shirt, straight pale-gray trousers and white-gray low-top sneakers. Keep same relaxed neutral standing pose and the existing separation of feet and hands; head, torso, pelvis, arms and feet turn together. No gesturing, no flying.
Composition: one person, entire feather tufts, all wings, hands and both feet visible with margins, portrait full-body photo, minimal perspective, same camera height. Light gray seamless studio background and floor, soft even lighting and faint contact shadow, realistic skin, feathers, hair and cloth textures.
Constraints: no halo, floating objects, text, watermark, labels, collage, second person or scene. Anatomically plausible wing attachments behind body. Do not mirror asymmetrical features or costume. Only the camera's view changes.
```

### right

```text
Use case: identity-preserve.
Asset type: ONE full-body modeling reference studio PHOTO of the SAME white owl furry angel character.
Primary request: change ONLY viewing angle to STRICT 90-degree RIGHT PROFILE, nose pointing toward the LEFT EDGE OF THE IMAGE. Only the right eye and right cheek visible, near right shoulder, torso and both shoe toes point horizontally LEFT. No three-quarter rotation and no head turn toward the camera.
Input image: the attached selected FRONT photo is authoritative for facial identity, hairstyle, costume, body proportions, wing shape and size, neutral pose, lighting and background. Do not redesign the character.
Invariants: exact same almost-HUMAN face with human nose and mouth, medium wavy brown side-parted hair, thin black rectangular clear-lens glasses, OPEN eyes when visible, gentle CLOSED-mouth expression, two white feather tufts above the hair, subtle white down at neck and wrists. Exactly two human-like arms with five-finger hands and two straight plantigrade legs. The wings are an additional SINGLE PAIR behind the shoulder blades, distinct from the human arms; realistic white feathers, same folded downward shape with tips ending near knees as in reference. Do not add extra wings or a tail.
Same cream-white open zipped hoodie, light-gray crewneck T-shirt, straight pale-gray trousers and white-gray low-top sneakers. Keep same relaxed neutral standing pose and the existing separation of feet and hands; head, torso, pelvis, arms and feet turn together. No gesturing, no flying.
Composition: one person, entire feather tufts, all wings, hands and both feet visible with margins, portrait full-body photo, minimal perspective, same camera height. Light gray seamless studio background and floor, soft even lighting and faint contact shadow, realistic skin, feathers, hair and cloth textures.
Constraints: no halo, floating objects, text, watermark, labels, collage, second person or scene. Anatomically plausible wing attachments behind body. Do not mirror asymmetrical features or costume. Only the camera's view changes.
```

### back

```text
Use case: identity-preserve.
Asset type: ONE full-body modeling reference studio PHOTO of the SAME white owl furry angel character.
Primary request: change ONLY viewing angle to STRICT STRAIGHT BACK VIEW, rotate 180 degrees AWAY from camera. Back of hair, back of white hoodie, backs of gray trousers, heels face camera symmetrically. NO face, nose, eyes or chest visible. Show both feather wings from the rear attached behind the shoulder blades through natural openings in the hoodie, same compact folded shape and feather layers as in reference. No head turned toward camera.
Input image: the attached selected FRONT photo is authoritative for facial identity, hairstyle, costume, body proportions, wing shape and size, neutral pose, lighting and background. Do not redesign the character.
Invariants: exact same almost-HUMAN face with human nose and mouth, medium wavy brown side-parted hair, thin black rectangular clear-lens glasses, OPEN eyes when visible, gentle CLOSED-mouth expression, two white feather tufts above the hair, subtle white down at neck and wrists. Exactly two human-like arms with five-finger hands and two straight plantigrade legs. The wings are an additional SINGLE PAIR behind the shoulder blades, distinct from the human arms; realistic white feathers, same folded downward shape with tips ending near knees as in reference. Do not add extra wings or a tail.
Same cream-white open zipped hoodie, light-gray crewneck T-shirt, straight pale-gray trousers and white-gray low-top sneakers. Keep same relaxed neutral standing pose and the existing separation of feet and hands; head, torso, pelvis, arms and feet turn together. No gesturing, no flying.
Composition: one person, entire feather tufts, all wings, hands and both feet visible with margins, portrait full-body photo, minimal perspective, same camera height. Light gray seamless studio background and floor, soft even lighting and faint contact shadow, realistic skin, feathers, hair and cloth textures.
Constraints: no halo, floating objects, text, watermark, labels, collage, second person or scene. Anatomically plausible wing attachments behind body. Do not mirror asymmetrical features or costume. Only the camera's view changes.
```

## Оригиналы ImageGen

- front: C:\Users\aleks\.codex\generated_images\01a0c583-0257-7e40-b103-451a0a5fabda\exec-35e2da4f-0f42-4c38-b8ac-14d4f9044fbb.png
- 45-left: C:\Users\aleks\.codex\generated_images\01a0c583-0257-7e40-b103-451a0a5fabda\exec-892d58d7-a2a6-4580-9998-9ba66d12da95.png
- 45-right: C:\Users\aleks\.codex\generated_images\01a0c583-0257-7e40-b103-451a0a5fabda\exec-ca037672-4b1d-4426-b416-26f0c0710670.png
- left: C:\Users\aleks\.codex\generated_images\01a0c583-0257-7e40-b103-451a0a5fabda\exec-e99eb274-bdaa-44f6-83a1-e3f9ae78c1ff.png
- right: C:\Users\aleks\.codex\generated_images\01a0c583-0257-7e40-b103-451a0a5fabda\exec-a63ad99c-03ef-428c-ba95-0e18a3f89c29.png
- back: C:\Users\aleks\.codex\generated_images\01a0c583-0257-7e40-b103-451a0a5fabda\exec-76401143-0b12-4c03-b824-31b947581baf.png

## Проверка

Все шесть выбранных изображений осмотрены: полный рост, обувь и крылья в кадре, открытые глаза в видимых лицах, очки и костюм сохранены. Оба профиля направлены согласно таблице; спина не показывает лицо. Положение головы и мелкие детали могут немного различаться: это сгенерированные фотографии, а не калиброванные виды готовой 3D-модели. Реконструкция Hunyuan пока не запускалась.
