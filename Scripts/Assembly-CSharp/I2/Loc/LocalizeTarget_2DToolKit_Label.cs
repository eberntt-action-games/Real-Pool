using UnityEngine;

namespace I2.Loc
{
	public class LocalizeTarget_2DToolKit_Label : LocalizeTarget<tk2dTextMesh>
	{
		private TextAnchor mOriginalAlignment = TextAnchor.MiddleCenter;

		private bool mInitializeAlignment = true;

		static LocalizeTarget_2DToolKit_Label()
		{
			AutoRegister();
		}

		[I2RuntimeInitialize]
		private static void AutoRegister()
		{
			LocalizationManager.RegisterTarget(new LocalizeTarget_2DToolKit_Label());
		}

		public override string GetName()
		{
			return "2DToolKit Label";
		}

		public override bool CanUseSecondaryTerm()
		{
			return true;
		}

		public override bool AllowMainTermToBeRTL()
		{
			return true;
		}

		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			tk2dTextMesh target = GetTarget(cmp);
			primaryTerm = target.text;
			secondaryTerm = ((!(target.font != null)) ? string.Empty : target.font.name);
		}

		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
			tk2dTextMesh target = GetTarget(cmp);
			tk2dFont secondaryTranslatedObj = cmp.GetSecondaryTranslatedObj<tk2dFont>(ref mainTranslation, ref secondaryTranslation);
			if (secondaryTranslatedObj != null && target.font != secondaryTranslatedObj)
			{
				target.font = secondaryTranslatedObj.data;
			}
			if (mInitializeAlignment)
			{
				mInitializeAlignment = false;
				mOriginalAlignment = target.anchor;
			}
			if (mainTranslation == null || !(target.text != mainTranslation))
			{
				return;
			}
			if (Localize.CurrentLocalizeComponent.CorrectAlignmentForRTL)
			{
				int anchor = (int)target.anchor;
				if (anchor % 3 == 0)
				{
					target.anchor = ((!LocalizationManager.IsRight2Left) ? mOriginalAlignment : (target.anchor + 2));
				}
				else if (anchor % 3 == 2)
				{
					target.anchor = ((!LocalizationManager.IsRight2Left) ? mOriginalAlignment : (target.anchor - 2));
				}
			}
			target.text = mainTranslation;
		}
	}
}
