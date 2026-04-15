using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000381 RID: 897
public class TutorialHook : MonoBehaviour
{
	// Token: 0x060017D6 RID: 6102 RVA: 0x000A0F60 File Offset: 0x0009F160
	private void EnableButton(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			if (param.toggleCollidersRecursively)
			{
				foreach (Collider collider in Util.FindAllComponents<Collider>(base.gameObject))
				{
					collider.enabled = true;
				}
			}
			else if (base.collider != null)
			{
				base.collider.enabled = true;
			}
			bool flag = this._savedAlphas.Count > 0;
			int num = 0;
			UIWidget[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				uiwidget.alpha = ((!flag) ? 1f : this._savedAlphas[num]);
				num++;
			}
			UILabel[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<UILabel>();
			foreach (UILabel uilabel in componentsInChildren2)
			{
				uilabel.enabled = true;
				uilabel.alpha = ((!flag) ? 1f : this._savedAlphas[num]);
				num++;
			}
			this._savedAlphas.Clear();
		}
	}

	// Token: 0x060017D7 RID: 6103 RVA: 0x000A10B8 File Offset: 0x0009F2B8
	private void DisableButton(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			bool flag = this._savedAlphas.Count == 0;
			if (param.toggleCollidersRecursively)
			{
				foreach (Collider collider in Util.FindAllComponents<Collider>(base.gameObject))
				{
					collider.enabled = false;
				}
			}
			else if (base.collider != null)
			{
				base.collider.enabled = false;
			}
			UIWidget[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				if (flag)
				{
					this._savedAlphas.Add(uiwidget.alpha);
				}
				uiwidget.alpha *= param.alpha;
			}
			UILabel[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<UILabel>();
			foreach (UILabel uilabel in componentsInChildren2)
			{
				if (flag)
				{
					this._savedAlphas.Add(uilabel.alpha);
				}
				uilabel.alpha *= param.alpha;
			}
		}
	}

	// Token: 0x060017D8 RID: 6104 RVA: 0x000A1200 File Offset: 0x0009F400
	private void TutorialHookEnableGlow(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "glow");
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, true);
			}
			else
			{
				global::UnityEngine.Debug.Log("Unable to find glow object in " + base.name);
			}
		}
	}

	// Token: 0x060017D9 RID: 6105 RVA: 0x000A1264 File Offset: 0x0009F464
	private void TutorialHookDisableGlow(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "glow");
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, false);
			}
			else
			{
				global::UnityEngine.Debug.Log("Unable to find glow object in " + base.name);
			}
		}
	}

	// Token: 0x040019FD RID: 6653
	public string _tutorialId;

	// Token: 0x040019FE RID: 6654
	private List<float> _savedAlphas = new List<float>();

	// Token: 0x02000382 RID: 898
	public class Parameters
	{
		// Token: 0x040019FF RID: 6655
		public string tutorialId;

		// Token: 0x04001A00 RID: 6656
		public float alpha;

		// Token: 0x04001A01 RID: 6657
		public bool toggleCollidersRecursively;
	}
}
