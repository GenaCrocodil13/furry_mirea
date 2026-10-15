# Саня-крокодил: референсы для Hunyuan

Самостоятельно придуманный прямоходящий крокодил: оливковая чешуя, светлая шея, янтарные глаза, тёмная футболка, серые брюки и кроссовки. Человеческие пропорции туловища и конечностей, один хвост. Исходных фотографий для него нет.

Шесть отдельных фотореалистичных PNG в полный рост, на светлом студийном фоне. Созданы встроенным ImageGen; боковые и задний виды сгенерированы по фронтальному изображению.

## Файлы

| Файл | Ракурс |
| --- | --- |
| crocodile-front.png | Спереди |
| crocodile-45-left.png | Левая сторона, около 45°; нос вправо |
| crocodile-45-right.png | Правая сторона, около 45°; нос влево |
| crocodile-left.png | Левый профиль; нос вправо |
| crocodile-right.png | Правый профиль; нос влево |
| crocodile-back.png | Со спины |

Названия left/right обозначают сторону самого персонажа. Верхний и нижний ракурсы в этот набор не входят.

## Проверка

Выбранные изображения осмотрены: полный рост, нейтральная поза, одежда и основные детали согласованы, направления соответствуют таблице. Это сгенерированные ракурсы: мелкие складки, пальцы и положение хвоста могут различаться. Реконструкция в Hunyuan ещё не запускалась.

## Точные промпты

`transparent_background: false`. Для front использованы исходные фотографии (если есть); для остальных видов — файл front этого набора.

### front

```text
Create ONE photorealistic full-body studio reference photograph of Sanya Crocodile, an original upright anthropomorphic crocodile university game character. One character, one FRONT view, no collage. Entire body and tail visible, feet not cropped, light neutral gray seamless background, evenly diffused studio lighting, minimal contact shadow, sharp natural realistic textures, no cinematic darkness. He walks and stands upright like a human: athletic human torso, two human-like arms and hands with short claws, two straight plantigrade legs, broad crocodilian head with a medium-length crocodile muzzle, friendly mischievous closed-mouth expression, open amber eyes, realistic olive-green scales and lighter cream throat, small ridges down the back and one thick crocodile tail curving gently to the character's left. Practical student outfit: plain charcoal short-sleeve T-shirt, loose medium-gray jogger trousers and simple dark sneakers. Relaxed symmetrical neutral standing A-pose, arms slightly away from torso, separated feet, eye-level camera with minimal perspective distortion. Adult male character. No props, no text, no logos, no watermark, no other people. This front photograph will anchor five consistent additional views for image-to-3D reconstruction.
```

### 45-left

```text
Use the attached FRONT character photo as the exact identity and costume reference. Generate ONE additional full-body studio reference photograph of the SAME upright anthropomorphic crocodile, rotated 45 degrees to reveal HIS LEFT SIDE: his crocodile nose points toward the RIGHT side of the image, the left side of his face and body is more visible than the right. This is a 45-degree three-quarter LEFT view, not a front or profile view. Preserve exactly his broad crocodile face, open amber eyes, olive-green scales, cream throat, muscular human-like upright torso and arms, charcoal short-sleeve T-shirt, medium-gray joggers, dark gray sneakers with white midsoles, original thick ridged crocodile tail and its natural attachment behind his hips. Same neutral A-pose, same body scale, same facial expression, no movement or props. Entire body, tail, head, hands and feet in frame. Same light gray seamless studio background and evenly diffused photographic lighting, sharp materials and minimal perspective distortion. Keep tail anatomically behind body and not sticking from the belly. Single character single image, no collage, no text, no logos, no watermark. Change only viewing angle.
```

### 45-right

```text
Create ONE additional photographic full-body studio image of the EXACT SAME character in the attached FRONT reference. Rotate the character exactly 45 degrees away from the frontal view toward the LEFT edge of the picture. The nose points clearly to the LEFT. Reveal the character's anatomically RIGHT cheek and RIGHT side of the torso. Three-quarter view, still both eyes partly visible. Preserve exactly the crocodile's head shape and medium muzzle, open amber eyes, olive-green and cream scales, muscular human-like upright body, charcoal short-sleeve T-shirt, medium-gray jogger trousers, gray-black sneakers with white midsoles, and one thick ridged crocodile tail attached behind the hips. Tail is part of the same anatomy and curves gently away from his body; preserve its length. Mouth closed, same relaxed expression. Keep the same upright neutral A-pose: arms slightly away from torso and feet slightly separated; change ONLY viewing angle. Entire head, ears/antlers if present, hands, tail and shoes inside the frame with margins. Same light gray seamless backdrop, even diffused studio lighting, eye-level minimal perspective, realistic crisp textures. No collage, no text, no watermark, no props, no additional characters.
```

### left

```text
Create ONE additional photographic full-body studio image of the EXACT SAME character in the attached FRONT reference. Exact 90-degree full-body profile view, nose pointing horizontally toward the RIGHT edge of the picture. Show the character's anatomically LEFT side from head to feet. Both shoulders should overlap in depth and only the near eye is visible. Do NOT make a three-quarter view. Preserve exactly the crocodile's head shape and medium muzzle, open amber eyes, olive-green and cream scales, muscular human-like upright body, charcoal short-sleeve T-shirt, medium-gray jogger trousers, gray-black sneakers with white midsoles, and one thick ridged crocodile tail attached behind the hips. Tail is part of the same anatomy and curves gently away from his body; preserve its length. Mouth closed, same relaxed expression. Keep the same upright neutral A-pose: arms slightly away from torso and feet slightly separated; change ONLY viewing angle. Entire head, ears/antlers if present, hands, tail and shoes inside the frame with margins. Same light gray seamless backdrop, even diffused studio lighting, eye-level minimal perspective, realistic crisp textures. No collage, no text, no watermark, no props, no additional characters.
```

### right

```text
Generate ONE new photorealistic full-body view of the SAME character as the attached frontal anchor image. Exact 90-degree full-body profile view, nose pointing horizontally toward the LEFT edge of the picture. Show the character's anatomically RIGHT side from head to feet. Both shoulders should overlap in depth and only the near eye is visible. Do NOT make a three-quarter view. Same crocodile head and closed-mouth expression, open amber eyes, olive-green scales, cream throat, muscular upright human-like body, charcoal short-sleeve T-shirt, medium-gray joggers, gray-black sneakers with white midsoles and the same thick ridged crocodile tail, attached behind his hips. Preserve exact anatomy, proportions, costume, neutral upright A-pose, facial identity, hairstyle, color palette and evenly lit light gray studio background. Change only the camera angle. The whole character including ears, antlers if applicable, hands, tail, shoes must fit in frame with margins. Eye-level camera with minimal perspective. Crisp realistic textures. No poses in motion, no collage, no props, no text, no watermark. EXACT SIDE PROFILE with nose pointing LEFT; no three-quarter angle.
```

### back

```text
Create ONE additional photographic full-body studio image of the EXACT SAME character in the attached FRONT reference. Exact 180-degree full-body view directly from BEHIND. The back of the head, back of the torso and backs of both legs face the camera. No face, nose or chest visible. Both ears, tail attachment and entire tail visible. Preserve exactly the crocodile's head shape and medium muzzle, open amber eyes, olive-green and cream scales, muscular human-like upright body, charcoal short-sleeve T-shirt, medium-gray jogger trousers, gray-black sneakers with white midsoles, and one thick ridged crocodile tail attached behind the hips. Tail is part of the same anatomy and curves gently away from his body; preserve its length. Mouth closed, same relaxed expression. Keep the same upright neutral A-pose: arms slightly away from torso and feet slightly separated; change ONLY viewing angle. Entire head, ears/antlers if present, hands, tail and shoes inside the frame with margins. Same light gray seamless backdrop, even diffused studio lighting, eye-level minimal perspective, realistic crisp textures. No collage, no text, no watermark, no props, no additional characters.
```

