# Артём — предварительный образ енота

Набор отдельных ракурсов для подготовки 3D-модели в Hunyuan. Выбор енота предварительный и может быть изменён пользователем. Это изображения-референсы, а не готовая 3D-модель.

Встроенный инструмент image_gen; CLI и API-скрипты не использовались. Фронтальный вид создан по двум фотографиям пользователя, уши уточнены отдельным редактированием. Все остальные пять видов созданы независимо по выбранному raccoon-front.png. Положение звёзд в обоих видах 45° исправлено целевым редактированием.

## Файлы и направления

| Файл | Вид | Проверенное направление |
| --- | --- | --- |
| raccoon-front.png | Front | Лицо и тело прямо к камере |
| raccoon-45-left.png | Front-left 45° | Видна левая сторона персонажа; нос вправо в кадре |
| raccoon-45-right.png | Front-right 45° | Видна правая сторона персонажа; нос влево в кадре |
| raccoon-left.png | Left profile | Строгий левый профиль; нос вправо в кадре |
| raccoon-right.png | Right profile | Строгий правый профиль; нос влево в кадре |
| raccoon-back.png | Back | Прямой вид сзади; лица не видно |

Право и лево — анатомические стороны персонажа. На фронтальном виде звёзды находятся слева для зрителя, на анатомически правой штанине. В обоих видах 45° звёзды остаются на правой ноге, расположенной справа в кадре после поворота. Левый профиль показывает обычную штанину; в правом профиле рисунок виден у переднего края правой штанины. Спина штанин без звёзд.

Сохранены почти человеческое узнаваемое лицо без вытянутой морды, открытые глаза, нейтральное выражение, каштановые волнистые волосы, небольшие округлые уши, деликатные отметины у глаз, мягкая серая шерсть у шеи и на кистях, один кольчатый хвост. Костюм: открытая светло-мятная худи, белая футболка с маленькой плашкой без читаемого текста, широкие светло-серые джинсы, белые кроссовки. A-поза, равномерное студийное освещение, светло-серый фон, полный рост без обрезания ушей, обуви, кистей или хвоста.

## Исходные фотографии

- Полный рост: C:/Users/aleks/AppData/Local/Temp/codex-clipboard-1f3db2a8-8836-4e27-876f-6f49b2f63e9f.png
- Портрет: C:/Users/aleks/AppData/Local/Temp/codex-clipboard-d7e6088e-d33b-47f8-a422-31747ac2fad1.png
- Фото codex-clipboard-bd9d0c78-cb4e-4354-989e-13023288a9ed.png — дубликат полного роста, не использовалось.

## Проверка

Каждый выбранный результат просмотрен визуально через view_image. Проверены: полный рост, лицо и глаза, одежда, направление ракурса, округлые уши, один хвост и анатомическая сторона рисунка на джинсах. Проект игры и код не изменялись. Изображения, созданные инструментом, оставлены в исходной папке generated_images; выбранные копии сохранены здесь.

## Точные промпты

### Front: initial generation

```text
Use case: stylized-concept
Asset type: single-view full-body character reference photograph for Hunyuan 3D reconstruction
Input images: Image 1 is a full-body identity and outfit reference; Image 2 is a face and hair identity reference. Use both only as references, do not reproduce their background, gesture, or expression.
Primary request: Create Artyom as a subtle anthropomorphic raccoon boy for a furry game, facing exactly forward in a neutral A-pose. His face must remain almost human and recognizable from the references: elongated oval face, the same nose and mouth shape, medium chestnut-brown wavy shaggy hair reaching the ears and nape with a loose fringe. No projecting animal snout. Both eyes open, relaxed neutral mouth, calm expression. Add two small rounded furry raccoon ears above the hair, soft gray fur at temples, neck and hands, and a very delicate dark gray outline around the eyes which does not obscure his recognizable face. Exactly one long gray and charcoal ringed raccoon tail, attached naturally at the lower back, hanging behind him with its tip curving slightly to his anatomical left.
Outfit: The same open pale mint-green hoodie as Image 1, a white T-shirt with a small simple pale rectangular patch on the upper chest with no legible writing, wide light-gray denim jeans, exactly one LARGE outlined distressed star patch on HIS ANATOMICAL RIGHT trouser leg (on the viewer's LEFT in this front view), white sneakers. Preserve the casual proportions and silhouette in the photograph. Clearly visible realistic denim, cotton and subtle fur textures.
Scene/backdrop: seamless light-gray studio floor and background, no props, no scenery.
Style/medium: sharp realistic character studio photograph, high material detail, realistic skin and hair, restrained furry transformation, no cartoon, no anime, no figurine or plastic.
Composition/framing: ONE character only, SINGLE image, straight-on front view with head, shoulders, hips and feet facing the camera; eye-level camera, minimal perspective distortion. Entire figure including ears, hands, sneakers and tail inside the frame with generous margin. Neutral A-pose: arms straight symmetrically about 25 degrees from the torso, hands relaxed, fingers visible, feet parallel shoulder-width apart. Body fully visible and evenly sized.
Lighting/mood: soft even studio illumination with no dramatic shadows.
Constraints: preserve likeness and outfit; star belongs exclusively to the character's RIGHT leg; the eye markings are subtle, not an opaque mask. Do not copy the hand gesture or tongue-out expression. No text, labels, watermark, collage, extra people, cropped extremities, duplicate limbs or multiple tails.
```

### Front: rounded-ear correction

```text
Use case: precise-object-edit
Asset type: full-body single front-view character reference photograph for Hunyuan
Input image: the generated Artyom raccoon front photograph is the EDIT TARGET.
Primary request: Change ONLY the two animal ears. Make them unmistakably small ROUNDED RACCOON EARS, with smoothly curved semi-circular top edges and rounded tips, a dark gray inner ear rim and gray-brown short fur outside. Both ears emerge naturally above the hair. Remove pointed cat-like tips. They must look like raccoon ears, not cat, fox or wolf ears.
Constraints: Keep EVERYTHING ELSE unchanged: recognizable almost-human face, open eyes, neutral expression, chestnut wavy shaggy hair, subtle gray eye markings, gray neck and hand fur, pale mint open hoodie, white T-shirt and plain chest patch, light-gray wide jeans, distressed large star design exclusively on the character's anatomical RIGHT leg at viewer LEFT, white shoes, exactly one ringed tail at viewer right, whole-body front A-pose, proportions, framing, light-gray studio backdrop, realistic photograph texture, even lighting. Single full-body image, no text, no labels, no collage, no cropped parts.
```

### 45-left: initial generation

```text
Use case: identity-preserve
Asset type: single-view full-body character reference photograph for Hunyuan 3D reconstruction
Input image: the supplied FRONT image is the identity, clothing, anatomy, pose, materials, light and backdrop reference. This is the SAME Artyom raccoon character seen from a new camera direction; do not create a different person or mirror the reference.
Primary request: Photograph the identical character in the requested rotated view below. Preserve his recognizable almost-human face, elongated oval face, nose and mouth, open eyes and neutral expression; medium chestnut-brown shaggy wavy hair with loose fringe and hair at the nape; two small ROUND raccoon ears with dark inner rims; delicate dark gray eye outlines and soft gray fur at temples, neck and hands. No protruding animal muzzle.
Outfit invariants: same open pale mint hoodie, identical hood resting at upper back, white T-shirt with the small unlettered rectangular chest patch, identical wide light-gray jeans, same chain of large distressed outlined stars ONLY on his ANATOMICAL RIGHT trouser leg, and same white sneakers. His ANATOMICAL LEFT leg is plain gray denim. The star design is a physical stitched design, never transfer it to the left leg when rotating. Exactly one ringed gray-and-charcoal furry tail attached to the center lower back, hanging behind the legs with the tip curving slightly toward his anatomical left. Preserve tail length, thickness, ring pattern and natural attachment.
Pose invariants: same symmetrical standing A-pose, straight arms about 25 degrees away from torso, hands relaxed, feet parallel shoulder-width apart. Rotate the complete rigid head, torso, arms, legs and feet together; no head turn independent of the body.
Style/medium: sharp realistic character studio photograph with natural skin, hair, cotton, denim and fur textures; no cartoon or toy.
Scene/backdrop and lighting: same seamless light-gray studio floor and background with soft even studio illumination; minimal perspective distortion, eye-level camera.
Composition/framing: ONE full-body figure, ONE single view, whole ears, hands, feet and tail inside the frame with margin and similar scale to reference. No labels, text, watermark, collage, extra people, duplicate limbs, extra tails, crops, or mirrored star placement.
Requested view: FRONT-LEFT THREE-QUARTER, exactly 45 degrees between straight front and pure LEFT profile. Camera sees the character's ANATOMICAL LEFT side and part of his front. His NOSE POINTS TO THE RIGHT SIDE OF THE IMAGE. The near left trouser leg is plain; the large star pattern remains on the far anatomical RIGHT leg and may be foreshortened. Both eyes can remain visible, the far eye narrower. Preserve A-pose in world space.
```

### 45-left: anatomical star correction

```text
Use case: precise-object-edit
Asset type: correct one anatomical outfit detail in a Hunyuan full-body character reference
Input image: this generated rotated photograph is the EDIT TARGET.
Primary request: Correct ONLY the placement of the distressed outlined star design on the jeans. This is the LEFT-side 45-degree view, nose points screen-right. The starred trouser leg currently on screen-left is the near ANATOMICAL LEFT leg. It must become completely plain gray denim. Put the same large distressed outlined stars on the OTHER, far ANATOMICAL RIGHT leg, which is the trouser leg on SCREEN-RIGHT in this image, with natural foreshortening.
This is a relocation, not duplication: remove all star outlines and decoration from the left anatomical leg, recreate the matching complete star design on the right anatomical leg, and keep all denim folds and seams natural.
Constraints: Preserve absolutely all other aspects of this photo, including camera direction, precise head and body rotation, recognizable face, open eyes, hairstyle, rounded raccoon ears, eye markings, neutral expression, pale mint open hoodie, white T-shirt, gray hand and neck fur, exactly one ringed tail, A-pose, white shoes, backdrop, lighting, full-body uncropped framing and photographic realism. Do not mirror or rotate the image. No additional decorations, text, labels or collage.
```

### 45-right: initial generation

```text
Use case: identity-preserve
Asset type: single-view full-body character reference photograph for Hunyuan 3D reconstruction
Input image: the supplied FRONT image is the identity, clothing, anatomy, pose, materials, light and backdrop reference. This is the SAME Artyom raccoon character seen from a new camera direction; do not create a different person or mirror the reference.
Primary request: Photograph the identical character in the requested rotated view below. Preserve his recognizable almost-human face, elongated oval face, nose and mouth, open eyes and neutral expression; medium chestnut-brown shaggy wavy hair with loose fringe and hair at the nape; two small ROUND raccoon ears with dark inner rims; delicate dark gray eye outlines and soft gray fur at temples, neck and hands. No protruding animal muzzle.
Outfit invariants: same open pale mint hoodie, identical hood resting at upper back, white T-shirt with the small unlettered rectangular chest patch, identical wide light-gray jeans, same chain of large distressed outlined stars ONLY on his ANATOMICAL RIGHT trouser leg, and same white sneakers. His ANATOMICAL LEFT leg is plain gray denim. The star design is a physical stitched design, never transfer it to the left leg when rotating. Exactly one ringed gray-and-charcoal furry tail attached to the center lower back, hanging behind the legs with the tip curving slightly toward his anatomical left. Preserve tail length, thickness, ring pattern and natural attachment.
Pose invariants: same symmetrical standing A-pose, straight arms about 25 degrees away from torso, hands relaxed, feet parallel shoulder-width apart. Rotate the complete rigid head, torso, arms, legs and feet together; no head turn independent of the body.
Style/medium: sharp realistic character studio photograph with natural skin, hair, cotton, denim and fur textures; no cartoon or toy.
Scene/backdrop and lighting: same seamless light-gray studio floor and background with soft even studio illumination; minimal perspective distortion, eye-level camera.
Composition/framing: ONE full-body figure, ONE single view, whole ears, hands, feet and tail inside the frame with margin and similar scale to reference. No labels, text, watermark, collage, extra people, duplicate limbs, extra tails, crops, or mirrored star placement.
Requested view: FRONT-RIGHT THREE-QUARTER, exactly 45 degrees between straight front and pure RIGHT profile. Camera sees the character's ANATOMICAL RIGHT side and part of his front. His NOSE POINTS TO THE LEFT SIDE OF THE IMAGE. The near anatomical RIGHT trouser leg carries the identical large outlined star pattern; the far left leg is plain. Both eyes can remain visible, the far eye narrower. Preserve A-pose in world space.
```

### 45-right: anatomical star correction

```text
Use case: precise-object-edit
Asset type: correct one anatomical outfit detail in a Hunyuan full-body character reference
Input image: this generated rotated photograph is the EDIT TARGET.
Primary request: Correct ONLY the placement of the distressed outlined star design on the jeans. This is the RIGHT-side 45-degree view, nose points screen-left. The starred trouser leg currently on screen-left is the far ANATOMICAL LEFT leg. It must become completely plain gray denim. Put the same large distressed outlined stars on the OTHER, near ANATOMICAL RIGHT leg, which is the trouser leg on SCREEN-RIGHT in this image.
This is a relocation, not duplication: remove all star outlines and decoration from the left anatomical leg, recreate the matching complete star design on the right anatomical leg, and keep all denim folds and seams natural.
Constraints: Preserve absolutely all other aspects of this photo, including camera direction, precise head and body rotation, recognizable face, open eyes, hairstyle, rounded raccoon ears, eye markings, neutral expression, pale mint open hoodie, white T-shirt, gray hand and neck fur, exactly one ringed tail, A-pose, white shoes, backdrop, lighting, full-body uncropped framing and photographic realism. Do not mirror or rotate the image. No additional decorations, text, labels or collage.
```

### Left profile

```text
Use case: identity-preserve
Asset type: single-view full-body character reference photograph for Hunyuan 3D reconstruction
Input image: the supplied FRONT image is the identity, clothing, anatomy, pose, materials, light and backdrop reference. This is the SAME Artyom raccoon character seen from a new camera direction; do not create a different person or mirror the reference.
Primary request: Photograph the identical character in the requested rotated view below. Preserve his recognizable almost-human face, elongated oval face, nose and mouth, open eyes and neutral expression; medium chestnut-brown shaggy wavy hair with loose fringe and hair at the nape; two small ROUND raccoon ears with dark inner rims; delicate dark gray eye outlines and soft gray fur at temples, neck and hands. No protruding animal muzzle.
Outfit invariants: same open pale mint hoodie, identical hood resting at upper back, white T-shirt with the small unlettered rectangular chest patch, identical wide light-gray jeans, same chain of large distressed outlined stars ONLY on his ANATOMICAL RIGHT trouser leg, and same white sneakers. His ANATOMICAL LEFT leg is plain gray denim. The star design is a physical stitched design, never transfer it to the left leg when rotating. Exactly one ringed gray-and-charcoal furry tail attached to the center lower back, hanging behind the legs with the tip curving slightly toward his anatomical left. Preserve tail length, thickness, ring pattern and natural attachment.
Pose invariants: same symmetrical standing A-pose, straight arms about 25 degrees away from torso, hands relaxed, feet parallel shoulder-width apart. Rotate the complete rigid head, torso, arms, legs and feet together; no head turn independent of the body.
Style/medium: sharp realistic character studio photograph with natural skin, hair, cotton, denim and fur textures; no cartoon or toy.
Scene/backdrop and lighting: same seamless light-gray studio floor and background with soft even studio illumination; minimal perspective distortion, eye-level camera.
Composition/framing: ONE full-body figure, ONE single view, whole ears, hands, feet and tail inside the frame with margin and similar scale to reference. No labels, text, watermark, collage, extra people, duplicate limbs, extra tails, crops, or mirrored star placement.
Requested view: STRICT LEFT PROFILE, EXACTLY 90 degrees from frontal. His NOSE POINTS SCREEN-RIGHT. The camera sees only his ANATOMICAL LEFT side. Head, torso, hips, knees, feet all face screen-right with no turn toward camera. Only the left eye is visible, no far eye. The nearer visible ANATOMICAL LEFT trouser leg must be PLAIN GRAY DENIM, no stars on this nearer left leg. The star patch is on the far ANATOMICAL RIGHT leg's FRONT surface, largely occluded by the plain nearer left leg; only a naturally foreshortened sliver at the far leg's front edge is acceptable. Tail extends behind him toward SCREEN-LEFT. This is a pure profile, not a three-quarter view. Arms retain their A-pose in world space and therefore naturally overlap in projection; do not rotate the arms toward camera.
```

### Right profile

```text
Use case: identity-preserve
Asset type: single-view full-body character reference photograph for Hunyuan 3D reconstruction
Input image: the supplied FRONT image is the identity, clothing, anatomy, pose, materials, light and backdrop reference. This is the SAME Artyom raccoon character seen from a new camera direction; do not create a different person or mirror the reference.
Primary request: Photograph the identical character in the requested rotated view below. Preserve his recognizable almost-human face, elongated oval face, nose and mouth, open eyes and neutral expression; medium chestnut-brown shaggy wavy hair with loose fringe and hair at the nape; two small ROUND raccoon ears with dark inner rims; delicate dark gray eye outlines and soft gray fur at temples, neck and hands. No protruding animal muzzle.
Outfit invariants: same open pale mint hoodie, identical hood resting at upper back, white T-shirt with the small unlettered rectangular chest patch, identical wide light-gray jeans, same chain of large distressed outlined stars ONLY on his ANATOMICAL RIGHT trouser leg, and same white sneakers. His ANATOMICAL LEFT leg is plain gray denim. The star design is a physical stitched design, never transfer it to the left leg when rotating. Exactly one ringed gray-and-charcoal furry tail attached to the center lower back, hanging behind the legs with the tip curving slightly toward his anatomical left. Preserve tail length, thickness, ring pattern and natural attachment.
Pose invariants: same symmetrical standing A-pose, straight arms about 25 degrees away from torso, hands relaxed, feet parallel shoulder-width apart. Rotate the complete rigid head, torso, arms, legs and feet together; no head turn independent of the body.
Style/medium: sharp realistic character studio photograph with natural skin, hair, cotton, denim and fur textures; no cartoon or toy.
Scene/backdrop and lighting: same seamless light-gray studio floor and background with soft even studio illumination; minimal perspective distortion, eye-level camera.
Composition/framing: ONE full-body figure, ONE single view, whole ears, hands, feet and tail inside the frame with margin and similar scale to reference. No labels, text, watermark, collage, extra people, duplicate limbs, extra tails, crops, or mirrored star placement.
Requested view: STRICT RIGHT PROFILE, EXACTLY 90 degrees from frontal. His NOSE POINTS SCREEN-LEFT. The camera sees only his ANATOMICAL RIGHT side. Head, torso, hips, knees, feet all face screen-left with no turn toward camera. Only the right eye is visible, no far eye. The nearer visible ANATOMICAL RIGHT trouser leg is the decorated leg: its same large distressed star patch lies on the FRONT surface of the leg, so it is naturally foreshortened near the screen-LEFT front edge of that visible leg, not moved to its side or back. The far ANATOMICAL LEFT leg is completely plain gray denim. Tail extends behind him toward SCREEN-RIGHT. This is a pure profile, not a three-quarter view. Arms retain their A-pose in world space and therefore naturally overlap in projection; do not rotate the arms toward camera.
```

### Back

```text
Use case: identity-preserve
Asset type: single-view full-body character reference photograph for Hunyuan 3D reconstruction
Input image: the supplied FRONT image is the identity, clothing, anatomy, pose, materials, light and backdrop reference. This is the SAME Artyom raccoon character seen from a new camera direction; do not create a different person or mirror the reference.
Primary request: Photograph the identical character in the requested rotated view below. Preserve his recognizable almost-human face, elongated oval face, nose and mouth, open eyes and neutral expression; medium chestnut-brown shaggy wavy hair with loose fringe and hair at the nape; two small ROUND raccoon ears with dark inner rims; delicate dark gray eye outlines and soft gray fur at temples, neck and hands. No protruding animal muzzle.
Outfit invariants: same open pale mint hoodie, identical hood resting at upper back, white T-shirt with the small unlettered rectangular chest patch, identical wide light-gray jeans, same chain of large distressed outlined stars ONLY on his ANATOMICAL RIGHT trouser leg, and same white sneakers. His ANATOMICAL LEFT leg is plain gray denim. The star design is a physical stitched design, never transfer it to the left leg when rotating. Exactly one ringed gray-and-charcoal furry tail attached to the center lower back, hanging behind the legs with the tip curving slightly toward his anatomical left. Preserve tail length, thickness, ring pattern and natural attachment.
Pose invariants: same symmetrical standing A-pose, straight arms about 25 degrees away from torso, hands relaxed, feet parallel shoulder-width apart. Rotate the complete rigid head, torso, arms, legs and feet together; no head turn independent of the body.
Style/medium: sharp realistic character studio photograph with natural skin, hair, cotton, denim and fur textures; no cartoon or toy.
Scene/backdrop and lighting: same seamless light-gray studio floor and background with soft even studio illumination; minimal perspective distortion, eye-level camera.
Composition/framing: ONE full-body figure, ONE single view, whole ears, hands, feet and tail inside the frame with margin and similar scale to reference. No labels, text, watermark, collage, extra people, duplicate limbs, extra tails, crops, or mirrored star placement.
Requested view: STRICT REAR VIEW, EXACTLY 180 degrees from frontal. Back of head, both shoulders, spine, hips, heels and backs of both sneakers face camera symmetrically. NO FACE, EYES OR NOSE VISIBLE. The pale mint hood rests centered across the upper back; sweatshirt hood down, no logos. Back of both trouser legs is PLAIN GRAY DENIM: the star patch is on the FRONT of the ANATOMICAL RIGHT leg and therefore not visible from behind; do not add stars to the backs of legs. Exactly one gray/charcoal ringed furry tail emerges naturally from the center lower back through a discreet opening at the waistband below the hoodie hem; it hangs behind the legs, tip curving slightly toward his anatomical left (screen-left in this back view). Show the entire tail clearly, no floating disconnected tail and no duplicate tail. Same symmetrical A-pose with hands turned naturally to show their backs. This is a straight back photograph, not a three-quarter view.
```


