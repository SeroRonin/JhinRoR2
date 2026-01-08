using System.Linq;
using UnityEngine;
using RoR2;

namespace JhinMod.Content.Components
{
    /// <summary>
    /// Tracker Component used by JhinTrackingSkillDef and DancingGrenade. Almost 1:1 with HuntressTracker, but we can't access the base Unity methods so we need a custom MonoBehavior.
    /// </summary>
    [RequireComponent(typeof(InputBankTest))]
    [RequireComponent(typeof(CharacterBody))]
    [RequireComponent(typeof(TeamComponent))]
    public class JhinTracker : MonoBehaviour
    {
        public float maxTrackingDistance = 40f;
        public float maxTrackingAngle = 25f;
        public float trackerUpdateFrequency = 10f;

        private HurtBox trackingTarget;

        private CharacterBody characterBody;
        private TeamComponent teamComponent;
        private InputBankTest inputBank;
        private SkillLocator skillLocator;
        private float trackerUpdateStopwatch;

        private Indicator indicator;
        private string indicatorPrefab = "Prefabs/HuntressTrackingIndicator"; //Replace with custom prefab later

        private readonly BullseyeSearch search = new BullseyeSearch();

        private void Awake()
        {
            indicator = new Indicator(gameObject, LegacyResourcesAPI.Load<GameObject>(indicatorPrefab));
        }

        private void Start()
        {
            characterBody = GetComponent<CharacterBody>();
            inputBank = GetComponent<InputBankTest>();
            teamComponent = GetComponent<TeamComponent>();
            skillLocator = GetComponent<SkillLocator>();
        }

        public HurtBox GetTrackingTarget()
        {
            return trackingTarget;
        }

        private void OnEnable()
        {
            indicator.active = true;
        }

        private void OnDisable()
        {
            indicator.active = false;
        }

        private void FixedUpdate()
        {
            if (skillLocator.secondary.skillOverrides.Length > 0)
                indicator.active = false;
            else 
                indicator.active = true;

            trackerUpdateStopwatch += Time.fixedDeltaTime;
            if (trackerUpdateStopwatch >= 1f / trackerUpdateFrequency)
            {
                trackerUpdateStopwatch -= 1f / trackerUpdateFrequency;
                HurtBox hurtBox = trackingTarget;
                Ray aimRay = new Ray(inputBank.aimOrigin, inputBank.aimDirection);
                SearchForTarget(aimRay);
                indicator.targetTransform = (trackingTarget ? trackingTarget.transform : null);
            }
        }

        private void SearchForTarget(Ray aimRay)
        {
            search.teamMaskFilter = TeamMask.GetUnprotectedTeams(teamComponent.teamIndex);
            search.filterByLoS = true;
            search.searchOrigin = aimRay.origin;
            search.searchDirection = aimRay.direction;
            search.sortMode = BullseyeSearch.SortMode.Distance;
            search.maxDistanceFilter = maxTrackingDistance;
            search.maxAngleFilter = maxTrackingAngle;
            search.RefreshCandidates();
            search.FilterOutGameObject(gameObject);
            trackingTarget = search.GetResults().FirstOrDefault<HurtBox>();
        }
    }
}
