# Андрей — медведь: изображения для Hunyuan 3D

Это Андрей, редкий NPC в компьютерном кабинете, играющий в Geometry Dash. Это отдельный персонаж, не Андрей Вадимович.

Создано встроенным ImageGen, 2026-10-09. Шесть отдельных полноразмерных фотографий на нейтральном сером фоне. Вид бурого медведя — предварительное творческое решение; лицо оставлено почти человеческим и узнаваемым по фотографии.

Исходное фото пользователя: C:/Users/aleks/AppData/Local/Temp/codex-clipboard-0cf29d7b-235f-4f7f-a5ef-41c2dd8558f8.png (фото 6).

Сохранены длинные тёмные волосы, усы и борода, широкое телосложение, яркий верх с котом, синие наушники на шее, сумка на правом бедре, серые узорчатые джинсы и массивные бежево-оливковые кроссовки. Добавлены круглые медвежьи уши, шерсть на шее и кистях, короткий круглый хвост. Баннер Эрена не включён: это отдельный реквизит для игры.

| Поле / ракурс | Файл | Проверка ориентации |
|---|---|---|
| Исходное изображение | bear-front.png | Лицо прямо в камеру |
| 45° слева | bear-45-left.png | Нос направлен к правому краю кадра |
| 45° справа | bear-45-right.png | Нос направлен к левому краю кадра |
| Слева | bear-left.png | Профиль, нос вправо |
| Справа | bear-right.png | Профиль, нос влево |
| Сзади | bear-back.png | Лица не видно |

Фотографии для верхнего / нижнего ракурса не создавались. Поза близка к нейтральной A-позе; это визуальные референсы, не готовая 3D-модель и не риг. Ассиметричные стороны одежды и сумки проверены вручную. Мелкие рисунки ткани могут не совпасть пиксель в пиксель между генерациями; основной рисунок, палитра, конструкция и сторона сумки сохранены.

## Выбранные оригиналы ImageGen

- front: C:\Users\aleks\.codex\generated_images\01a1220a-770f-7123-ba1d-8c1e88397fb5\exec-07660a31-ef66-4457-a20a-b771e79d7b6f.png
- 45-left: C:\Users\aleks\.codex\generated_images\01a1220a-770f-7123-ba1d-8c1e88397fb5\exec-65b22175-77a1-4925-964e-e02259875ad6.png
- 45-right: C:\Users\aleks\.codex\generated_images\01a1220a-770f-7123-ba1d-8c1e88397fb5\exec-8791b4f7-f9f6-4680-be88-cd08dd5ce7cb.png
- left: C:\Users\aleks\.codex\generated_images\01a1220a-770f-7123-ba1d-8c1e88397fb5\exec-bf2d8523-a876-4e1e-977f-44e6318b9238.png
- right: C:\Users\aleks\.codex\generated_images\01a1220a-770f-7123-ba1d-8c1e88397fb5\exec-d19325d6-22a5-49d7-9bfc-38342838048a.png
- back: C:\Users\aleks\.codex\generated_images\01a1220a-770f-7123-ba1d-8c1e88397fb5\exec-abb52023-0b5a-43ae-a0dc-77b26fdffbfd.png

Первый вариант фронта сохранён отдельно в variants/bear-front-first.png; не использовать для Hunyuan. Оригинал: C:\Users\aleks\.codex\generated_images\01a1220a-770f-7123-ba1d-8c1e88397fb5\exec-33e15929-a543-4e98-96c2-eaf0968bf70f.png.

## Точные промпты

### Создание фронта

Use case: identity-preserve. Asset type: ONE full-body FRONT photographic character reference for image-to-3D reconstruction.
Input image 1 is a visual identity and clothing reference of Andrey, a male university Geometry Dash NPC. Transform him into a subtle brown bear furry while keeping his almost-human recognizable face: long dark hair tied behind his head, mustache and small chin beard, broad strong build. Do NOT create an animal muzzle; preserve a human nose, human mouth and recognizable facial structure. Add two rounded brown bear ears above the hair, subtle realistic brown fur at neck and hands, and one small rounded bear tail.
Create one single FRONT VIEW studio photograph, whole body looking straight toward camera, eyes open, mouth closed, relaxed neutral symmetrical A-pose, hands empty and slightly away from hips, both legs straight with feet separated. Human-shaped torso, five-finger humanlike hands, plantigrade legs. Entire hair, ears, hands and both feet inside frame, comfortable margins.
Preserve the distinctive reference outfit: bright green-magenta-purple-gray patchwork long-sleeve shirt with many irregular colorful shapes and a central cat illustration; no need to recreate illegible words. Blue over-ear headphones around neck. Gray crossbody strap runs from his anatomical RIGHT shoulder to small charcoal side bag at his anatomical LEFT hip (the bag appears on IMAGE RIGHT in this front image). Wide gray jeans with white decorative patterns on anatomical LEFT trouser leg, chunky beige-olive sneakers. Keep clothing believable with clean fabric detail and realistic construction.
Pale neutral gray seamless studio background, evenly diffused light, subtle foot contact shadow, sharp realistic textures, photographic natural skin and hair, eye-level near-orthographic lens minimal perspective. ONE person only, one angle only, no collage, no labels, no watermarks, no other objects, no handheld banner. Full clothing, adult character.

### Коррекция хвоста выбранного фронта

Use case: precise-object-edit. This image is the exact character front reference to preserve. Change ONLY the fur tail beside the character's right hip (IMAGE LEFT, behind his shoulder bag): remove that elongated shaggy brown appendage entirely. The character is a BROWN BEAR furry, with one very small compact round bear tail at the BACK of the pelvis, naturally hidden in this front view. Keep everything else exactly unchanged: human face, long dark hair, round bear ears, body build, blue headphones, patchwork cat shirt, furry hands, bag on anatomical RIGHT hip with strap from LEFT shoulder, trousers, sneakers, A-pose, studio lighting, framing and gray background. Do not add any visible tail at the side in the FRONT view. One full body front photograph.

### 45-left

Use case: identity-preserve. Asset type: ONE photorealistic full-body studio character photograph for image-to-3D reconstruction. Input image is the exact FRONT character identity, clothing, body shape, colors and scale anchor. Produce a DIFFERENT VIEW of this SAME man, no redesign and no mirroring.
Keep his recognizable almost-human face, human nose and mouth, long tied-back dark hair, mustache and chin beard, strong broad build, rounded brown bear ears, furry brown wrists/hands/neck, one SMALL compact ROUND bear tail at the back of his pelvis. NO elongated furry tail; tail is hidden in front and only visible naturally behind him in side/back views.
Preserve blue over-ear headphones around neck, green-magenta-purple-gray patchwork shirt with central cat picture ON THE FRONT ONLY and varied patches/shapes, same wide patterned gray jeans, same beige-olive chunky sneakers. The shirt is asymmetrical: anatomical RIGHT front chest (IMAGE LEFT in source front) is GREEN with pale stars; anatomical LEFT front chest (IMAGE RIGHT in source) has dark irregular spots over blue/purple with magenta shoulder. Keep these on actual same body sides when rotating; do not horizontally mirror. The gray bag strap runs from anatomical LEFT shoulder to charcoal bag on anatomical RIGHT hip. Keep bag and strap on their actual body sides. Hands empty, five fingers, human torso/plantigrade legs.
Keep the same relaxed neutral slightly open A-pose with separated feet. Pale gray seamless background, diffuse even studio light, sharp fabric/hair/skin detail, tiny foot contact shadow, eye-level minimal perspective, entire ears/hair/hands/feet in frame, generous margin. ONE character, ONE angle only, no collage, no text/watermark, no banner.
CAMERA/ORIENTATION REQUIRED: Rotate the whole character exactly 45 degrees so his NOSE points toward the RIGHT EDGE OF THE IMAGE. Show his anatomical LEFT cheek, LEFT shoulder, LEFT arm and LEFT leg nearest camera. This is a three-quarter view, both eyes still partly visible. Bag at anatomical RIGHT hip is on the far side and mostly occluded by his body.

### 45-right

Use case: identity-preserve. Asset type: ONE photorealistic full-body studio character photograph for image-to-3D reconstruction. Input image is the exact FRONT character identity, clothing, body shape, colors and scale anchor. Produce a DIFFERENT VIEW of this SAME man, no redesign and no mirroring.
Keep his recognizable almost-human face, human nose and mouth, long tied-back dark hair, mustache and chin beard, strong broad build, rounded brown bear ears, furry brown wrists/hands/neck, one SMALL compact ROUND bear tail at the back of his pelvis. NO elongated furry tail; tail is hidden in front and only visible naturally behind him in side/back views.
Preserve blue over-ear headphones around neck, green-magenta-purple-gray patchwork shirt with central cat picture ON THE FRONT ONLY and varied patches/shapes, same wide patterned gray jeans, same beige-olive chunky sneakers. The shirt is asymmetrical: anatomical RIGHT front chest (IMAGE LEFT in source front) is GREEN with pale stars; anatomical LEFT front chest (IMAGE RIGHT in source) has dark irregular spots over blue/purple with magenta shoulder. Keep these on actual same body sides when rotating; do not horizontally mirror. The gray bag strap runs from anatomical LEFT shoulder to charcoal bag on anatomical RIGHT hip. Keep bag and strap on their actual body sides. Hands empty, five fingers, human torso/plantigrade legs.
Keep the same relaxed neutral slightly open A-pose with separated feet. Pale gray seamless background, diffuse even studio light, sharp fabric/hair/skin detail, tiny foot contact shadow, eye-level minimal perspective, entire ears/hair/hands/feet in frame, generous margin. ONE character, ONE angle only, no collage, no text/watermark, no banner.
CAMERA/ORIENTATION REQUIRED: Rotate the whole character exactly 45 degrees so his NOSE points toward the LEFT EDGE OF THE IMAGE. Show his anatomical RIGHT cheek, RIGHT shoulder, RIGHT arm and RIGHT leg nearest camera. This is a three-quarter view, both eyes still partly visible. Bag at anatomical RIGHT hip is on the near side, clearly visible.

### left

Use case: identity-preserve. Asset type: ONE photorealistic full-body studio character photograph for image-to-3D reconstruction. Input image is the exact FRONT character identity, clothing, body shape, colors and scale anchor. Produce a DIFFERENT VIEW of this SAME man, no redesign and no mirroring.
Keep his recognizable almost-human face, human nose and mouth, long tied-back dark hair, mustache and chin beard, strong broad build, rounded brown bear ears, furry brown wrists/hands/neck, one SMALL compact ROUND bear tail at the back of his pelvis. NO elongated furry tail; tail is hidden in front and only visible naturally behind him in side/back views.
Preserve blue over-ear headphones around neck, green-magenta-purple-gray patchwork shirt with central cat picture ON THE FRONT ONLY and varied patches/shapes, same wide patterned gray jeans, same beige-olive chunky sneakers. The shirt is asymmetrical: anatomical RIGHT front chest (IMAGE LEFT in source front) is GREEN with pale stars; anatomical LEFT front chest (IMAGE RIGHT in source) has dark irregular spots over blue/purple with magenta shoulder. Keep these on actual same body sides when rotating; do not horizontally mirror. The gray bag strap runs from anatomical LEFT shoulder to charcoal bag on anatomical RIGHT hip. Keep bag and strap on their actual body sides. Hands empty, five fingers, human torso/plantigrade legs.
Keep the same relaxed neutral slightly open A-pose with separated feet. Pale gray seamless background, diffuse even studio light, sharp fabric/hair/skin detail, tiny foot contact shadow, eye-level minimal perspective, entire ears/hair/hands/feet in frame, generous margin. ONE character, ONE angle only, no collage, no text/watermark, no banner.
CAMERA/ORIENTATION REQUIRED: Exact 90-degree SIDE PROFILE. His NOSE points toward the RIGHT EDGE OF THE IMAGE. Show the anatomical LEFT cheek/ear/shoulder/body side nearest camera. ONE eye visible, shoulders overlap, no frontal chest view. Bag at anatomical RIGHT hip is on the far side, mostly concealed.

#### Финальная коррекция сумки

Input image 1 is the EDIT TARGET: the current exact side profile facing IMAGE RIGHT. Input image 2 is the FRONT identity and bag placement reference.
Change ONLY the shoulder bag visibility. Keep the whole man and everything else exactly unchanged. In the front reference, the bag is at IMAGE LEFT hip (man's anatomical RIGHT hip), with strap from IMAGE RIGHT shoulder down to IMAGE LEFT hip. In this profile facing IMAGE RIGHT, we see the same green chest side with pale stars, which is the bag side. The bag MUST therefore be visible on the NEAR hip, beside/behind the near hand: add the same compact charcoal shoulder bag at near hip, attached to gray crossbody strap, preserving its exact design and size. Keep the green star side of chest, face/ear/hair, cat shirt, jeans, shoes, small round tail and 90-degree profile pose unchanged. Do not rotate the man or mirror the image. Pale gray background and whole body composition unchanged. One single full-body photograph.

### right

Use case: identity-preserve. Asset type: ONE photorealistic full-body studio character photograph for image-to-3D reconstruction. Input image is the exact FRONT character identity, clothing, body shape, colors and scale anchor. Produce a DIFFERENT VIEW of this SAME man, no redesign and no mirroring.
Keep his recognizable almost-human face, human nose and mouth, long tied-back dark hair, mustache and chin beard, strong broad build, rounded brown bear ears, furry brown wrists/hands/neck, one SMALL compact ROUND bear tail at the back of his pelvis. NO elongated furry tail; tail is hidden in front and only visible naturally behind him in side/back views.
Preserve blue over-ear headphones around neck, green-magenta-purple-gray patchwork shirt with central cat picture ON THE FRONT ONLY and varied patches/shapes, same wide patterned gray jeans, same beige-olive chunky sneakers. The shirt is asymmetrical: anatomical RIGHT front chest (IMAGE LEFT in source front) is GREEN with pale stars; anatomical LEFT front chest (IMAGE RIGHT in source) has dark irregular spots over blue/purple with magenta shoulder. Keep these on actual same body sides when rotating; do not horizontally mirror. The gray bag strap runs from anatomical LEFT shoulder to charcoal bag on anatomical RIGHT hip. Keep bag and strap on their actual body sides. Hands empty, five fingers, human torso/plantigrade legs.
Keep the same relaxed neutral slightly open A-pose with separated feet. Pale gray seamless background, diffuse even studio light, sharp fabric/hair/skin detail, tiny foot contact shadow, eye-level minimal perspective, entire ears/hair/hands/feet in frame, generous margin. ONE character, ONE angle only, no collage, no text/watermark, no banner.
CAMERA/ORIENTATION REQUIRED: Exact 90-degree SIDE PROFILE. His NOSE points toward the LEFT EDGE OF THE IMAGE. Show the anatomical RIGHT cheek/ear/shoulder/body side nearest camera. ONE eye visible, shoulders overlap, no frontal chest view. Bag at anatomical RIGHT hip is on the near side, clearly visible.

#### Финальная коррекция сумки

Input image 1 is the EDIT TARGET: the current exact side profile facing IMAGE LEFT. Input image 2 is the FRONT identity and bag placement reference.
Change ONLY the shoulder bag visibility. Keep the whole man and everything else exactly unchanged. The front anchor has bag at IMAGE LEFT hip (man's anatomical RIGHT hip), and strap from IMAGE RIGHT shoulder to IMAGE LEFT hip. In this profile facing IMAGE LEFT, the near chest is the spotted/magenta side and the bag is on the FAR side of his body. Remove the clearly visible black shoulder bag from the front edge of his hip, leaving it naturally occluded behind the body; retain the gray strap where visible on the front chest. Keep same spotted shoulder, face, bear ears, hair, cat shirt, wide gray jeans, sneakers, furry hands, small round tail and exact 90-degree profile pose, lighting/background/framing. Do not rotate or mirror the man. One single full-body photograph.

### back

Use case: identity-preserve. Asset type: ONE photorealistic full-body studio character photograph for image-to-3D reconstruction. Input image is the exact FRONT character identity, clothing, body shape, colors and scale anchor. Produce a DIFFERENT VIEW of this SAME man, no redesign and no mirroring.
Keep his recognizable almost-human face, human nose and mouth, long tied-back dark hair, mustache and chin beard, strong broad build, rounded brown bear ears, furry brown wrists/hands/neck, one SMALL compact ROUND bear tail at the back of his pelvis. NO elongated furry tail; tail is hidden in front and only visible naturally behind him in side/back views.
Preserve blue over-ear headphones around neck, green-magenta-purple-gray patchwork shirt with central cat picture ON THE FRONT ONLY and varied patches/shapes, same wide patterned gray jeans, same beige-olive chunky sneakers. The shirt is asymmetrical: anatomical RIGHT front chest (IMAGE LEFT in source front) is GREEN with pale stars; anatomical LEFT front chest (IMAGE RIGHT in source) has dark irregular spots over blue/purple with magenta shoulder. Keep these on actual same body sides when rotating; do not horizontally mirror. The gray bag strap runs from anatomical LEFT shoulder to charcoal bag on anatomical RIGHT hip. Keep bag and strap on their actual body sides. Hands empty, five fingers, human torso/plantigrade legs.
Keep the same relaxed neutral slightly open A-pose with separated feet. Pale gray seamless background, diffuse even studio light, sharp fabric/hair/skin detail, tiny foot contact shadow, eye-level minimal perspective, entire ears/hair/hands/feet in frame, generous margin. ONE character, ONE angle only, no collage, no text/watermark, no banner.
CAMERA/ORIENTATION REQUIRED: Exact 180-degree BACK view, head and torso facing directly AWAY from camera. No face, eyes, nose, chest, central cat graphic or headphone ear cushions facing camera. Show the BACK of his tied-back dark hair, back of brown bear ears, rear of multicolored patchwork long-sleeve top, rear of wide gray jeans and sneakers. Small round brown bear tail at rear pelvis. Bag stays anatomical RIGHT hip and therefore appears on IMAGE RIGHT in this rear view. A gray strap crosses his back from LEFT shoulder toward RIGHT hip.
