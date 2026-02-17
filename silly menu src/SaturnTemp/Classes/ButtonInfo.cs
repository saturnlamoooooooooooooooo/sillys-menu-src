using System;

namespace SaturnTemp.Classes
{
	// Token: 0x02000011 RID: 17
	public class ButtonInfo
	{
		// Token: 0x04000041 RID: 65
		public string buttonText = "-";

		// Token: 0x04000042 RID: 66
		public string overlapText = null;

		// Token: 0x04000043 RID: 67
		public Action method = null;

		// Token: 0x04000044 RID: 68
		public Action enableMethod = null;

		// Token: 0x04000045 RID: 69
		public Action disableMethod = null;

		// Token: 0x04000046 RID: 70
		public bool enabled = false;

		// Token: 0x04000047 RID: 71
		public bool isTogglable = true;

		// Token: 0x04000048 RID: 72
		public string toolTip = "This button doesn't have a tooltip/tutorial.";
	}
}
