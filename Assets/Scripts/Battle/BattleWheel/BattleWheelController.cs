using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Battle.BattleWheel
{
    public class BattleWheelController : MonoBehaviour
    {
        public List<WheelSectionDatas> sections = new List<WheelSectionDatas>();
        
        public Transform wheelPoint;
        public Transform wheelTransform;

        public BattleWheelSection allyAttack_prefab;
        public BattleWheelSection allyDefence_prefab;
        public BattleWheelSection allySurvival_prefab;

        public BattleWheelSection enemyAttack_prefab;
        public BattleWheelSection enemyDefence_prefab;
        public BattleWheelSection enemySurvival_prefab;


        public GameObject iconPrefab_attack;
        public GameObject iconPrefab_defence;
        public GameObject iconPrefab_survival;

        public GameObject icon_attack;
        public GameObject icon_defence;
        public GameObject icon_survival;

        public float IconDistanceFromCenter = 1f;

        public void CreateWheel(float allyAttack, float allyDefence, float allySurvival, float enemyAttack, float enemyDefence, float enemySurvival)
        {
            if(sections == null)
            {
                sections = new List<WheelSectionDatas>();
                CreateNewSections();
            }
            else
            {
                
                foreach(WheelSectionDatas section in sections)
                {
                    if(section.section != null)
                    {
                        section.section.DestroyThis();
                    }
                }

                
            }

            SetSectionPowers(allyAttack, allyDefence, allySurvival, enemyAttack, enemyDefence, enemySurvival);
            SetSectionAngles();
            UpdateSectionUI();


        }

        float minDegreesToMonopolizeIson = 60f;
        float minRationTOMonopolizeIcon = 2f;

        public void UpdateIcons()
        {
            UpdateIcons(BattleWheelSection.SectionType.Attack);
            UpdateIcons(BattleWheelSection.SectionType.Defence);
            UpdateIcons(BattleWheelSection.SectionType.Survive);
        }

        private void UpdateIcons(BattleWheelSection.SectionType sectionType)
        {
            WheelSectionDatas allyData = null;
            WheelSectionDatas enemyData = null;

            foreach(WheelSectionDatas sectionData in sections)
            {
                if (sectionData.section != null && sectionData.section.sectionType == sectionType)
                {
                    if (sectionData.section.isPositive)
                    {
                        allyData = sectionData;
                    }
                    else
                    {
                        enemyData = sectionData;
                    }
                }
            }

            if (allyData == null && enemyData == null)
            {
                return;
            }

            if (allyData == null && enemyData != null)
            {
                if (enemyData.fillAngle <= 0) return;

                //Solo enemy;
                float angle = enemyData.startAngle + enemyData.fillAngle / 2;
                Vector3 pos = GetPositionAtAngle(angle, IconDistanceFromCenter);
                SetIcon(pos, angle, sectionType);
                return;
            }

            if (allyData != null && enemyData == null)
            {
                if (allyData.fillAngle <= 0) return;

                //Solo ally;
                float angle = allyData.startAngle + allyData.fillAngle / 2;
                Vector3 pos = GetPositionAtAngle(angle, IconDistanceFromCenter);
                SetIcon(pos, angle, sectionType);
                return;
            }


            if (allyData.fillAngle / enemyData.fillAngle >= minRationTOMonopolizeIcon)
            {
                if(allyData.fillAngle >= minDegreesToMonopolizeIson)
                {
                    //Solo ally;
                    float angle = allyData.startAngle + allyData.fillAngle / 2;
                    Vector3 pos = GetPositionAtAngle(angle, IconDistanceFromCenter);
                    SetIcon(pos, angle, sectionType);
                    return;
                }
            }

            if (enemyData.fillAngle / allyData.fillAngle >= minRationTOMonopolizeIcon)
            {
                if (enemyData.fillAngle >= minDegreesToMonopolizeIson)
                {
                    //Solo enemy;
                    float angle = enemyData.startAngle + enemyData.fillAngle / 2;
                    Vector3 pos = GetPositionAtAngle(angle, IconDistanceFromCenter);
                    SetIcon(pos, angle, sectionType);
                    return;
                }
            }

            //Both;
            float angleBoth = allyData.startAngle + (allyData.fillAngle + enemyData.fillAngle) / 2;
            Vector3 posBoth = GetPositionAtAngle(angleBoth, IconDistanceFromCenter);
            SetIcon(posBoth, angleBoth, sectionType);
        }

        private void SetIcon(Vector3 pos, float rotation, BattleWheelSection.SectionType sectionType)
        {
            switch (sectionType)
            {
                case BattleWheelSection.SectionType.Attack:
                    {
                        if(icon_attack == null)
                        {
                            icon_attack = Instantiate(iconPrefab_attack, wheelTransform.transform);

                        }

                        icon_attack.transform.localPosition = pos;
                        icon_attack.transform.localRotation = Quaternion.Euler(0, 0, rotation);
                        break;
                    }
                case BattleWheelSection.SectionType.Defence:
                    {
                        if (icon_attack == null)
                        {
                            icon_defence = Instantiate(iconPrefab_defence, wheelTransform.transform);

                        }

                        icon_defence.transform.localPosition = pos;
                        icon_defence.transform.localRotation = Quaternion.Euler(0, 0, rotation);
                        break;
                    }
                case BattleWheelSection.SectionType.Survive:
                    {
                        if (icon_survival == null)
                        {
                            icon_survival = Instantiate(iconPrefab_survival, wheelTransform.transform);

                        }

                        icon_survival.transform.localPosition = pos;
                        icon_survival.transform.localRotation = Quaternion.Euler(0, 0, rotation);
                        break;
                    }
            }
        }

        void CreateNewSections()
        {
            sections.Add(new WheelSectionDatas(Instantiate(allyAttack_prefab, wheelTransform)));
            sections.Add(new WheelSectionDatas(Instantiate(enemyAttack_prefab, wheelTransform)));

            sections.Add(new WheelSectionDatas(Instantiate(allyDefence_prefab, wheelTransform)));
            sections.Add(new WheelSectionDatas(Instantiate(enemyDefence_prefab, wheelTransform)));

            sections.Add(new WheelSectionDatas(Instantiate(allySurvival_prefab, wheelTransform)));
            sections.Add(new WheelSectionDatas(Instantiate(enemySurvival_prefab, wheelTransform)));
        }

        private void SetSectionPowers(float allyAttack, float allyDefence, float allySurvival, float enemyAttack, float enemyDefence, float enemySurvival)
        {
            foreach (WheelSectionDatas section in sections)
            {
                if (section.section.sectionType == BattleWheelSection.SectionType.Attack)
                {
                    if (section.section.isPositive)
                    {
                        section.power = allyAttack;
                    }
                    else
                    {
                        section.power = enemyAttack;
                    }
                }
                else if (section.section.sectionType == BattleWheelSection.SectionType.Defence)
                {
                    if (section.section.isPositive)
                    {
                        section.power = allyDefence;
                    }
                    else
                    {
                        section.power = enemyDefence;
                    }
                }
                else if (section.section.sectionType == BattleWheelSection.SectionType.Survive)
                {
                    if (section.section.isPositive)
                    {
                        section.power = allySurvival;
                    }
                    else
                    {
                        section.power = enemySurvival;
                    }
                }
            }
        }

        private void SetSectionAngles()
        {
            float powerSum = 0;

            foreach (WheelSectionDatas section in sections)
            {
                powerSum += section.power;
            }

            float curentAngle = 0;
            float curentFill = 0;

            foreach (WheelSectionDatas section in sections)
            {
                section.startAngle = curentAngle;
                curentFill = 360 * (section.power / powerSum);
                curentAngle += curentFill;
                section.fillAngle = curentAngle;
            }

        }

        private void UpdateSectionUI()
        {
            foreach (WheelSectionDatas section in sections)
            {
                section.section.UpdateSection(section.startAngle, section.fillAngle, 0);
            }
        }

        public float FindAngle()
        {
            return GetAngle(wheelTransform.up, wheelPoint.up);
        }

        public BattleWheelSection GetSection(float curentAngle)
        {
            float dif = 0;

            foreach (WheelSectionDatas section in sections)
            {
                dif = curentAngle - section.startAngle - section.fillAngle;

                if(dif <= 0)
                {
                    return section.section;
                }
            }

            if(sections.Count > 0)
                return sections[sections.Count - 1].section;
            else
                return null;
        }

        private float GetAngle(Vector3 start, Vector3 point)
        {
            float angle = Vector3.Angle(start, point);

            if(start.x < point.x)
            {
                angle = 360f - angle;
            }

            return angle;
        }

        public class WheelSectionDatas
        {
            public BattleWheelSection section;

            public float power;

            public float startAngle;
            public float fillAngle;

            public WheelSectionDatas(BattleWheelSection section)
            {
                this.section = section;
            }
        }

        private Vector3 GetPositionAtAngle(float angleInDegrees, float distance)
        {
            // Convert angle to radians
            float angleInRadians = angleInDegrees * Mathf.Deg2Rad;

            // Calculate position using trigonometry
            float x = Mathf.Cos(angleInRadians) * distance;
            float y = Mathf.Sin(angleInRadians) * distance;

            return new Vector3(x, y, 0);
        }

    }
}