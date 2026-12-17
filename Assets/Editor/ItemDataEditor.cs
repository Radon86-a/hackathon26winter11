using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(MonoModule))]
public class ItemDataEditor : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        // 折りたたみ（Foldout）の描画
        Rect foldoutRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, label, true);

        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;
            float lineHeight = EditorGUIUtility.singleLineHeight;
            float spacing = 2f;
            float y = position.y + lineHeight + spacing;

            // 各プロパティを取得
            var typeProp = property.FindPropertyRelative(nameof(MonoModule.moduleType));
            var nameProp = property.FindPropertyRelative(nameof(MonoModule.module_name));
            var positionProp = property.FindPropertyRelative(nameof(MonoModule.module_positions));
            var modelProp = property.FindPropertyRelative(nameof(MonoModule.module_model_id));
            var imageProp = property.FindPropertyRelative(nameof(MonoModule.module_image));
            var tiaProp = property.FindPropertyRelative(nameof(MonoModule.module_tia));
            var atkProp = property.FindPropertyRelative(nameof(MonoModule.attack_power));
            var defProp = property.FindPropertyRelative(nameof(MonoModule.defense_power));
            var healProp = property.FindPropertyRelative(nameof(MonoModule.heal_amount));
            var cooltimeProp = property.FindPropertyRelative(nameof(MonoModule.cooltime));
            var elementProp = property.FindPropertyRelative(nameof(MonoModule.element));
            var supportProp = property.FindPropertyRelative(nameof(MonoModule.support_amount));
            var player_supportProp = property.FindPropertyRelative(nameof(MonoModule.player_support_object));
            var module_supportProp = property.FindPropertyRelative(nameof(MonoModule.module_support_object));
            var supportPositionProp = property.FindPropertyRelative(nameof(MonoModule.support_positions));
            var voteElementProp = property.FindPropertyRelative(nameof(MonoModule.vote_element));
            var elementVoteAmountProp = property.FindPropertyRelative(nameof(MonoModule.element_vote_amount));
            var descProp = property.FindPropertyRelative(nameof(MonoModule.description));

            // 1. 種類の描画（★修正4: 変更された瞬間に再描画する）
            EditorGUI.BeginChangeCheck();
            EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), typeProp, new GUIContent("種類"));
            if (EditorGUI.EndChangeCheck())
            {
                property.serializedObject.ApplyModifiedProperties();
            }
            y += lineHeight + spacing;

            // 2. 共通項目の描画
            EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), nameProp, new GUIContent("モジュール名"));
            y += lineHeight + spacing;

            // ★修正2: List<Vector2> は展開時の高さを取得し、第4引数に true を渡す
            float posListHeight = EditorGUI.GetPropertyHeight(positionProp, true);
            EditorGUI.PropertyField(new Rect(position.x, y, position.width, posListHeight), positionProp, new GUIContent("モジュールの大きさ"), true);
            y += posListHeight + spacing;

            EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), modelProp, new GUIContent("モジュールの型"));
            y += lineHeight + spacing;

            EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), imageProp, new GUIContent("モジュールの画像"));
            y += lineHeight + spacing;

            EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), tiaProp, new GUIContent("モジュールのティア"));
            y += lineHeight + spacing;

            // 3. 種類に応じたステータスの切り替え描画
            ModuleType currentType = (ModuleType)typeProp.intValue;
            switch (currentType)
            {
                case ModuleType.Attack:
                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), atkProp, new GUIContent("攻撃力"));
                    y += lineHeight + spacing;

                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), cooltimeProp, new GUIContent("クールタイム[s]"));
                    y += lineHeight + spacing;

                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), elementProp, new GUIContent("属性"));
                    y += lineHeight + spacing;
                    break;

                case ModuleType.Defense:
                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), defProp, new GUIContent("防御力"));
                    y += lineHeight + spacing;

                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), cooltimeProp, new GUIContent("クールタイム[s]"));
                    y += lineHeight + spacing;
                    break;

                case ModuleType.Heal:
                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), healProp, new GUIContent("回復量"));
                    y += lineHeight + spacing;

                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), cooltimeProp, new GUIContent("クールタイム[s]"));
                    y += lineHeight + spacing;
                    break;

                case ModuleType.ModuleSupport:
                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), supportProp, new GUIContent("効果量"));
                    y += lineHeight + spacing;

                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), module_supportProp, new GUIContent("強化項目"));
                    y += lineHeight + spacing;

                    // ★修正2: Support用の List<Vector2> も高さを動的に取得して描画
                    float supPosListHeight = EditorGUI.GetPropertyHeight(supportPositionProp, true);
                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, supPosListHeight), supportPositionProp, new GUIContent("効果範囲"), true);
                    y += supPosListHeight + spacing;

                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), voteElementProp, new GUIContent("投票属性"));
                    y += lineHeight + spacing;

                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), elementVoteAmountProp, new GUIContent("属性投票量"));
                    y += lineHeight + spacing;
                    break;

                case ModuleType.PlayerSupport:
                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), player_supportProp, new GUIContent("強化項目"));
                    y += lineHeight + spacing;

                    EditorGUI.PropertyField(new Rect(position.x, y, position.width, lineHeight), supportProp, new GUIContent("効果量"));
                    y += lineHeight + spacing;
                    break;
            }

            // 4. 説明文の描画
            float descHeight = EditorGUI.GetPropertyHeight(descProp);
            EditorGUI.PropertyField(new Rect(position.x, y, position.width, descHeight), descProp, new GUIContent("説明文"));

            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }

    // ★修正3: 実際の全項目・リスト展開分の高さを正確に計算する
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float lineHeight = EditorGUIUtility.singleLineHeight;
        float spacing = 2f;
        float height = lineHeight; // 折りたたみヘッダー分

        if (property.isExpanded)
        {
            var typeProp = property.FindPropertyRelative(nameof(MonoModule.moduleType));
            var positionProp = property.FindPropertyRelative(nameof(MonoModule.module_positions));
            var modelProp = property.FindPropertyRelative(nameof(MonoModule.module_model_id));
            var supportPositionProp = property.FindPropertyRelative(nameof(MonoModule.support_positions));
            var descProp = property.FindPropertyRelative(nameof(MonoModule.description));

            // 共通項目（種類、モジュール名、型、画像、ティア の5行分）
            height += (lineHeight + spacing) * 5;

            // 共通リスト（モジュールの大きさ）の高さ
            height += EditorGUI.GetPropertyHeight(positionProp, true) + spacing;

            // 種類ごとの追加項目分の高さ
            ModuleType currentType = (ModuleType)typeProp.intValue;
            switch (currentType)
            {
                case ModuleType.Attack:
                    // 攻撃力、クールタイム、属性 の3行分
                    height += (lineHeight + spacing) * 3;
                    break;

                case ModuleType.Defense:
                case ModuleType.Heal:
                    // 防御力(or回復量)、クールタイム の2行分
                    height += (lineHeight + spacing) * 2;
                    break;

                case ModuleType.ModuleSupport:
                    // 効果量、投票属性、属性投票量 の3行分 ＋ 効果範囲リストの高さ
                    height += (lineHeight + spacing) * 4;
                    height += EditorGUI.GetPropertyHeight(supportPositionProp, true) + spacing;
                    break;

                case ModuleType.PlayerSupport:
                    // 効果量
                    height += (lineHeight + spacing) * 2;
                    height += EditorGUI.GetPropertyHeight(supportPositionProp, true) + spacing;
                    break;
            }

            // 説明文の高さ + 下部余白
            height += EditorGUI.GetPropertyHeight(descProp) + 4f;
        }

        return height;
    }
}
