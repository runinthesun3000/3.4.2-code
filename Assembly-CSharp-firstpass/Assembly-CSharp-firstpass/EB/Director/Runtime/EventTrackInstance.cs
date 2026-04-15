using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000C6 RID: 198
	public class EventTrackInstance : TrackInstance
	{
		// Token: 0x060005EC RID: 1516 RVA: 0x00028F2C File Offset: 0x0002712C
		public override void Update(float frameTime)
		{
			int num = (int)frameTime;
			while (this._lastFrame <= num)
			{
				for (int i = this._lastIndex; i < this._track.frames.Count; i++)
				{
					KeyFrame keyFrame = this._track.frames[i];
					if (keyFrame.frame == this._lastFrame)
					{
						this._parent.FireEvent(keyFrame.StringValue);
						this._lastIndex = i + 1;
					}
					else if (keyFrame.frame > this._lastFrame)
					{
						break;
					}
				}
				this._lastFrame++;
			}
		}

		// Token: 0x040003F7 RID: 1015
		private int _lastFrame;

		// Token: 0x040003F8 RID: 1016
		private int _lastIndex;
	}
}
