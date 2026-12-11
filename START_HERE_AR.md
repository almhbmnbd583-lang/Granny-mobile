# Granny-Mobile — ملفات البداية

هذه ملفات سكربت أولية لمشروع Unity، وليست لعبة مكتملة أو ملف APK جاهزًا.

## الإعداد
1. افتح Unity Hub على كمبيوتر وأنشئ مشروع 3D.
2. انسخ مجلد Assets إلى المشروع.
3. أنشئ لاعبًا وأضف إليه CharacterController ووسم Player.
4. أضف MobilePlayerController إلى اللاعب، واجعل الكاميرا ابنًا له واسحبها إلى Camera Pivot.
5. أضف NavMeshAgent وGrannyChaseAI إلى شخصية المطاردة، ثم عيّن اللاعب في خانة Player. يلزم إعداد NavMesh للمشهد.
6. أضف KeyInventory إلى اللاعب، وKeyPickup إلى المفتاح مع Collider مفعّل كـ Is Trigger.
7. أضف LockedDoor إلى الباب، واستدعِ TryOpen من زر التفاعل مع تمرير KeyInventory.

## التحكم
على الكمبيوتر: WASD أو الأسهم للحركة.
على الهاتف: اسحب النصف الأيسر للحركة والنصف الأيمن للنظر.

## ملاحظة
يلزم Unity Editor على كمبيوتر لإكمال المشهد وبناء نسخة Android. هذه الملفات لا تتضمن مجسمات أو أصواتًا أو مشهدًا جاهزًا.