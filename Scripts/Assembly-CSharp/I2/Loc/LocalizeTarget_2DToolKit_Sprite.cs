namespace I2.Loc
{
	public class LocalizeTarget_2DToolKit_Sprite : LocalizeTarget<tk2dBaseSprite>
	{
		static LocalizeTarget_2DToolKit_Sprite()
		{
			AutoRegister();
		}

		[I2RuntimeInitialize]
		private static void AutoRegister()
		{
			LocalizationManager.RegisterTarget(new LocalizeTarget_2DToolKit_Sprite());
		}

		public override string GetName()
		{
			return "2DToolKit Sprite";
		}

		public override bool CanUseSecondaryTerm()
		{
			return true;
		}

		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			tk2dBaseSprite target = GetTarget(cmp);
			primaryTerm = ((target.CurrentSprite == null) ? string.Empty : target.CurrentSprite.name);
			secondaryTerm = ((!(target.Collection != null)) ? null : target.Collection.spriteCollectionName);
		}

		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
			tk2dBaseSprite target = GetTarget(cmp);
			tk2dSpriteCollection secondaryTranslatedObj = cmp.GetSecondaryTranslatedObj<tk2dSpriteCollection>(ref mainTranslation, ref secondaryTranslation);
			if (secondaryTranslatedObj != null)
			{
				if (target.CurrentSprite.name != mainTranslation || target.Collection.name != secondaryTranslation)
				{
					target.SetSprite(secondaryTranslatedObj.spriteCollection, mainTranslation);
				}
			}
			else if (target.CurrentSprite.name != mainTranslation)
			{
				target.SetSprite(mainTranslation);
			}
		}
	}
}
