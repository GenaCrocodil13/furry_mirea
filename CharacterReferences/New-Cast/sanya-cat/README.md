# Другой Саня — кот: изображения для Hunyuan

Набор создан встроенным инструментом imagegen, без CLI/API. Это шесть отдельных фотореалистичных PNG полного роста; основной файл — `cat-front.png`. Остальные пять ракурсов получены по этому фронтальному изображению, чтобы сохранять лицо, костюм и пропорции.

Выбор животного **предварительный**: для первого варианта выбран кот. Фурри-образ сохраняет почти человеческое лицо без звериной морды, с кошачьими ушами, одним светло-серым хвостом и небольшой шерстью на висках, шее и кистях.

Открытые серо-голубые глаза, закрытый рот и нейтральное выражение заданы для модельного референса. Реальный цвет глаз на фото не виден. Нижняя одежда не показана на исходных фото: для набора выбраны простые тёмные прямые брюки и чёрные кеды. Аниме-повязка на шее — декоративная деталь костюма.

## Файлы

| Файл | Вид | Направление носа на изображении |
| --- | --- | --- |
| cat-front.png | Спереди | Прямо в камеру |
| cat-45-left.png | Левая сторона, около 45° | Вправо |
| cat-45-right.png | Правая сторона, около 45° | Влево |
| cat-left.png | Левый профиль | Вправо |
| cat-right.png | Правый профиль | Влево |
| cat-back.png | Строго со спины | Лицо скрыто |

## Проверка и ограничения

Каждое выбранное изображение осмотрено: полный рост с ушами, кистями, хвостом и обувью в кадре; светлый студийный фон; нейтральная A-поза; открытые глаза на видимых лицах, закрытый рот; профильные направления соответствуют таблице. Ошибочный первый вариант 45-right, повернувшийся вправо на изображении, заменён исправленным; исходник оставлен в папке generated_images, но в набор не включён.

Это сгенерированные виды, а не калиброванные снимки одной 3D-модели: мелкие складки одежды, положение пальцев и силуэт хвоста могут различаться. Набор ещё не проверен запуском реконструкции Hunyuan.

## Исходные фото

1. C:/Users/aleks/AppData/Local/Temp/codex-clipboard-9d3b0d03-385c-4c7a-853e-34d98116b916.png
2. C:/Users/aleks/AppData/Local/Temp/codex-clipboard-b745e10f-fd60-439a-a5a3-0c7281a86fe2.png

## Точные промпты и результаты

### front

Сохранённый файл: C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-front.png

Файл встроенного imagegen (оригинал сохранён): C:/Users/aleks/.codex/generated_images/01a11ae5-a2ea-7a90-89f1-753d92d07e04/exec-d2853f8b-7b05-4a4a-ad31-4d44556d31a9.png

referenced_image_paths: `C:/Users/aleks/AppData/Local/Temp/codex-clipboard-9d3b0d03-385c-4c7a-853e-34d98116b916.png`, `C:/Users/aleks/AppData/Local/Temp/codex-clipboard-b745e10f-fd60-439a-a5a3-0c7281a86fe2.png`

transparent_background: false

```text
Use case: identity-preserve.
Asset type: photorealistic full-body character reference for Hunyuan 3D reconstruction, one separate FRONT image.
Input images: Image 1 and Image 2 are identity and upper-clothing reference photos of the same person. Preserve the person's recognizable nearly human face: short straight ash-light-brown hair with a short fringe, light complexion, elongated oval face, straight nose, slender jaw and natural facial proportions. Use both references. Their closed-eye/tongue-out expression must be changed: BOTH EYES OPEN, grey-blue eyes looking straight ahead, mouth CLOSED, neutral relaxed expression, no tongue visible.
Scene/backdrop: plain uniform light-grey studio background and floor, soft even neutral studio lighting, only a faint contact shadow.
Subject: one slim, softly androgynous male cat-themed furry game character standing upright like a person, with the recognizable HUMAN face from the references. Two realistic triangular light-grey cat ears emerge naturally from the hair. Short light-grey fur appears subtly ONLY at the temples, sides of neck and hands. Human-shaped hands with five fingers. One anatomically attached light-grey furry cat tail emerges from the rear waist and hangs downward behind the legs, with the tip slightly curved outward so its single silhouette is visible. The face stays nearly human with natural human skin, human nose and human mouth, NO animal muzzle or elongated snout.
Clothing: same black casual jacket from references, open front with zipper, plain black T-shirt with the clearly visible narrow white round neckline, a black decorative anime-style fabric neck band with a dark metal plate and simple engraved spiral emblem as in the references, no leash or chain, neutral costume detail. Plain dark straight trousers and simple black low-top canvas sneakers, no branding. Fully clothed, no exposed torso.
Composition/framing: STRICT straight front view, head and body facing camera, symmetrical neutral relaxed A-pose; straight legs with feet shoulder-width apart, arms 25 degrees away from torso, elbows straight, fingers relaxed. Camera at waist/chest height, long focal length with minimal perspective, all body including ear tips, hands, tail and soles completely in frame with generous small margins. Single centered person, portrait composition. Photorealistic studio photograph with realistic skin, hair, cloth and fur textures.
Constraints: This is a clean modelling reference, not a scene. No background people, no props, no furniture, no text, no watermark, no labels, no collage, no multiple views in one image. No cartoon or anime illustration, no stylized oversized head, no sexualized clothing, pose or expression. Exactly one tail, two cat ears, two arms and two legs. Keep the distinctive haircut, recognizable human facial proportions, black jacket and white T-shirt neckline.
```

### 45-left

Сохранённый файл: C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-45-left.png

Файл встроенного imagegen (оригинал сохранён): C:\Users\aleks\.codex\generated_images\01a11ae5-a2ea-7a90-89f1-753d92d07e04\exec-d2455fe0-7370-4dc1-bd07-5273633133da.png

referenced_image_paths: `C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-front.png`

transparent_background: false

```text
Use case: identity-preserve. Asset type: separate full-body modelling reference for Hunyuan 3D.
Primary request: rotate only the ENTIRE character from the supplied front reference to a 45-degree LEFT-SIDE THREE-QUARTER view. The camera sees the character's anatomical LEFT cheek and LEFT side of his body. His nose and the front of his torso point diagonally toward the RIGHT side of the image, halfway between straight front and right-facing profile. This is NOT a right-side view. Head, torso, pelvis, arms and feet rotate together as a single consistent posed figure. He looks straight forward in the direction his nose points, eyes OPEN, mouth CLOSED; do not turn his head back toward camera.
Input image: the attached FRONT image is the authoritative identity, costume, anatomy, pose, scale, lighting and material reference. Show exactly this same character; do not redesign him. Preserve his recognizable nearly human light-skinned face, short ash-light-brown fringe, open grey-blue eyes, closed mouth and neutral expression. Preserve two grey triangular cat ears, subtle short grey fur at temples/neck/hands, natural human face with no animal muzzle, five-finger human-shaped hands, and exactly one light-grey furry cat tail attached to the rear waist. Preserve his black open zip jacket with collar, black T-shirt with narrow white round neckline, black anime-style decorative neckband and dark metal spiral plate, plain dark straight trousers and black canvas low-top sneakers. The tail's tip bends toward the character's anatomical LEFT as in the front reference; do not mirror the outfit or tail. Preserve the same neutral relaxed A-pose with straight legs shoulder-width apart and arms slightly away from torso, relaxed hands. Photorealistic studio photograph, real cloth/hair/skin/fur textures. Uniform light-grey studio background/floor, soft even light, faint contact shadow. Portrait image of ONE centered character only, full body including ear tips, hands, single tail and shoes entirely visible with margins, long-lens minimal perspective. No text, watermark, labels, diagrams, multiple figures or multiple views, no props, no scene, no sexualized pose or costume.
```

### 45-right

Сохранённый файл: C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-45-right.png

Файл встроенного imagegen (оригинал сохранён): C:\Users\aleks\.codex\generated_images\01a11ae5-a2ea-7a90-89f1-753d92d07e04\exec-f69236f7-24b6-4268-897f-abcc0b62b082.png

referenced_image_paths: `C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-front.png`

transparent_background: false

```text
Use case: identity-preserve. Make ONE full-body photograph of this SAME character TURNED TOWARD THE LEFT EDGE OF THE PICTURE at a 45-degree three-quarter angle. His NOSE MUST POINT TO SCREEN LEFT, not screen right. His right cheek is the visible near cheek. The front of his chest, knees and both shoes point diagonally to the LEFT EDGE OF THE PICTURE. His whole body and head rotate together 45 degrees from the front reference. Eyes remain OPEN and look toward SCREEN LEFT, mouth CLOSED. This must be visibly the opposite direction from a right-facing image. Keep neutral A-pose. Input image: the attached FRONT image is the authoritative identity, costume, anatomy, pose, scale, lighting and material reference. Show exactly this same character; do not redesign him. Preserve his recognizable nearly human light-skinned face, short ash-light-brown fringe, open grey-blue eyes, closed mouth and neutral expression. Preserve two grey triangular cat ears, subtle short grey fur at temples/neck/hands, natural human face with no animal muzzle, five-finger human-shaped hands, and exactly one light-grey furry cat tail attached to the rear waist. Preserve his black open zip jacket with collar, black T-shirt with narrow white round neckline, black anime-style decorative neckband and dark metal spiral plate, plain dark straight trousers and black canvas low-top sneakers. The tail's tip bends toward the character's anatomical LEFT as in the front reference; do not mirror the outfit or tail. Preserve the same neutral relaxed A-pose with straight legs shoulder-width apart and arms slightly away from torso, relaxed hands. Photorealistic studio photograph, real cloth/hair/skin/fur textures. Uniform light-grey studio background/floor, soft even light, faint contact shadow. Portrait image of ONE centered character only, full body including ear tips, hands, single tail and shoes entirely visible with margins, long-lens minimal perspective. No text, watermark, labels, diagrams, multiple figures or multiple views, no props, no scene, no sexualized pose or costume.
```

### left

Сохранённый файл: C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-left.png

Файл встроенного imagegen (оригинал сохранён): C:\Users\aleks\.codex\generated_images\01a11ae5-a2ea-7a90-89f1-753d92d07e04\exec-23625072-f83c-4f65-b8cd-e5589d70f40f.png

referenced_image_paths: `C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-front.png`

transparent_background: false

```text
Use case: identity-preserve. Make ONE full-body photograph of this SAME character in a STRICT 90-degree side profile, FACING THE RIGHT EDGE OF THE PICTURE. His NOSE MUST POINT TO SCREEN RIGHT. We see the character's anatomical LEFT profile: left cheek, left ear and left shoulder are nearest camera. Face in exact profile, only ONE eye visible; head, chest, hips, knees and both shoes point horizontally RIGHT together. No three-quarter view, do not look at camera. Eyes OPEN, mouth CLOSED. Camera remains at the same height and the neutral A-pose is unchanged in 3D, so the far arm and far leg may overlap the near ones naturally. Input image: the attached FRONT image is the authoritative identity, costume, anatomy, pose, scale, lighting and material reference. Show exactly this same character; do not redesign him. Preserve his recognizable nearly human light-skinned face, short ash-light-brown fringe, open grey-blue eyes, closed mouth and neutral expression. Preserve two grey triangular cat ears, subtle short grey fur at temples/neck/hands, natural human face with no animal muzzle, five-finger human-shaped hands, and exactly one light-grey furry cat tail attached to the rear waist. Preserve his black open zip jacket with collar, black T-shirt with narrow white round neckline, black anime-style decorative neckband and dark metal spiral plate, plain dark straight trousers and black canvas low-top sneakers. The tail's tip bends toward the character's anatomical LEFT as in the front reference; do not mirror the outfit or tail. Preserve the same neutral relaxed A-pose with straight legs shoulder-width apart and arms slightly away from torso, relaxed hands. Photorealistic studio photograph, real cloth/hair/skin/fur textures. Uniform light-grey studio background/floor, soft even light, faint contact shadow. Portrait image of ONE centered character only, full body including ear tips, hands, single tail and shoes entirely visible with margins, long-lens minimal perspective. No text, watermark, labels, diagrams, multiple figures or multiple views, no props, no scene, no sexualized pose or costume.
```

### right

Сохранённый файл: C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-right.png

Файл встроенного imagegen (оригинал сохранён): C:\Users\aleks\.codex\generated_images\01a11ae5-a2ea-7a90-89f1-753d92d07e04\exec-c4793220-cd83-4d8f-89e0-15c5288790a8.png

referenced_image_paths: `C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-front.png`

transparent_background: false

```text
Use case: identity-preserve. Make ONE full-body photograph of this SAME character in a STRICT 90-degree side profile, FACING THE LEFT EDGE OF THE PICTURE. His NOSE MUST POINT TO SCREEN LEFT. We see the character's anatomical RIGHT profile: right cheek, right ear and right shoulder are nearest camera. Face in exact profile, only ONE eye visible; head, chest, hips, knees and both shoes point horizontally LEFT together. No three-quarter view, do not look at camera. Eyes OPEN, mouth CLOSED. Camera remains at the same height and the neutral A-pose is unchanged in 3D, so the far arm and far leg may overlap the near ones naturally. Input image: the attached FRONT image is the authoritative identity, costume, anatomy, pose, scale, lighting and material reference. Show exactly this same character; do not redesign him. Preserve his recognizable nearly human light-skinned face, short ash-light-brown fringe, open grey-blue eyes, closed mouth and neutral expression. Preserve two grey triangular cat ears, subtle short grey fur at temples/neck/hands, natural human face with no animal muzzle, five-finger human-shaped hands, and exactly one light-grey furry cat tail attached to the rear waist. Preserve his black open zip jacket with collar, black T-shirt with narrow white round neckline, black anime-style decorative neckband and dark metal spiral plate, plain dark straight trousers and black canvas low-top sneakers. The tail's tip bends toward the character's anatomical LEFT as in the front reference; do not mirror the outfit or tail. Preserve the same neutral relaxed A-pose with straight legs shoulder-width apart and arms slightly away from torso, relaxed hands. Photorealistic studio photograph, real cloth/hair/skin/fur textures. Uniform light-grey studio background/floor, soft even light, faint contact shadow. Portrait image of ONE centered character only, full body including ear tips, hands, single tail and shoes entirely visible with margins, long-lens minimal perspective. No text, watermark, labels, diagrams, multiple figures or multiple views, no props, no scene, no sexualized pose or costume.
```

### back

Сохранённый файл: C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-back.png

Файл встроенного imagegen (оригинал сохранён): C:\Users\aleks\.codex\generated_images\01a11ae5-a2ea-7a90-89f1-753d92d07e04\exec-220e0e21-0355-4ef0-a463-9b3976f77ebb.png

referenced_image_paths: `C:/Users/aleks/OneDrive/Рабочий стол/projects/furr/CharacterReferences/New-Cast/sanya-cat/cat-front.png`

transparent_background: false

```text
Use case: identity-preserve. Asset type: separate full-body BACK modelling reference for Hunyuan 3D.
Primary request: show ONE photograph of the exact same character from the supplied front reference, turned 180 degrees away from camera in STRICT STRAIGHT BACK VIEW. The back of his head, back of both ears, back of jacket, back of trousers and heels face camera symmetrically. His face and eyes are entirely hidden; do not turn head toward camera and do not show his cheek. Entire body faces directly away in the same neutral A-pose, arms slightly away from torso, relaxed fingers, feet shoulder-width apart. Maintain the same body height, silhouette, short ash-light-brown haircut, grey cat ears, hand fur, open-front black jacket design with a plain back and same waist hem/cuffs, dark trousers and black low-top sneakers from the reference.
Exactly ONE grey furry cat tail emerges anatomically from the middle of the rear waistband through a small clothing opening, hangs behind the legs and gently bends toward the character's anatomical LEFT, which is the LEFT SIDE of the picture in this back view. Tail length and thickness match the front reference. The plain rear face of the black fabric neckband is visible below hair. No rear emblem added. Do not add extra accessories, patterns, new garments or new seams.
Input image: the attached FRONT image is the authoritative identity, costume, anatomy, pose, scale, lighting and material reference. Show exactly this same character; do not redesign him. Preserve his recognizable nearly human light-skinned face, short ash-light-brown fringe, open grey-blue eyes, closed mouth and neutral expression. Preserve two grey triangular cat ears, subtle short grey fur at temples/neck/hands, natural human face with no animal muzzle, five-finger human-shaped hands, and exactly one light-grey furry cat tail attached to the rear waist. Preserve his black open zip jacket with collar, black T-shirt with narrow white round neckline, black anime-style decorative neckband and dark metal spiral plate, plain dark straight trousers and black canvas low-top sneakers. The tail's tip bends toward the character's anatomical LEFT as in the front reference; do not mirror the outfit or tail. Preserve the same neutral relaxed A-pose with straight legs shoulder-width apart and arms slightly away from torso, relaxed hands. Photorealistic studio photograph, real cloth/hair/skin/fur textures. Uniform light-grey studio background/floor, soft even light, faint contact shadow. Portrait image of ONE centered character only, full body including ear tips, hands, single tail and shoes entirely visible with margins, long-lens minimal perspective. No text, watermark, labels, diagrams, multiple figures or multiple views, no props, no scene, no sexualized pose or costume.
```

