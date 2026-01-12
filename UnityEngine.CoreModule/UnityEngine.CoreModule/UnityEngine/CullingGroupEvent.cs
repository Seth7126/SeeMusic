using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000160 RID: 352
	[StructLayout(2)]
	public struct CullingGroupEvent
	{
		// Token: 0x06000645 RID: 1605 RVA: 0x00014564 File Offset: 0x00012764
		// Note: this type is marked as 'beforefieldinit'.
		static CullingGroupEvent()
		{
			Il2CppClassPointerStore<CullingGroupEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "CullingGroupEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CullingGroupEvent>.NativeClassPtr);
			CullingGroupEvent.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingGroupEvent>.NativeClassPtr, "m_Index");
			CullingGroupEvent.NativeFieldInfoPtr_m_PrevState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingGroupEvent>.NativeClassPtr, "m_PrevState");
			CullingGroupEvent.NativeFieldInfoPtr_m_ThisState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingGroupEvent>.NativeClassPtr, "m_ThisState");
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000145D0 File Offset: 0x000127D0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CullingGroupEvent>.NativeClassPtr, ref this));
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x000145E4 File Offset: 0x000127E4
		public int index
		{
			get
			{
				return this.m_Index;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x000145FC File Offset: 0x000127FC
		public bool isVisible
		{
			get
			{
				return (this.m_ThisState & 128) > 0;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x00014620 File Offset: 0x00012820
		public bool wasVisible
		{
			get
			{
				return (this.m_PrevState & 128) > 0;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x00014644 File Offset: 0x00012844
		public bool hasBecomeVisible
		{
			get
			{
				return this.isVisible && !this.wasVisible;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0001466C File Offset: 0x0001286C
		public bool hasBecomeInvisible
		{
			get
			{
				return !this.isVisible && this.wasVisible;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x00014690 File Offset: 0x00012890
		public int currentDistance
		{
			get
			{
				return (int)(this.m_ThisState & 127);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x000146AC File Offset: 0x000128AC
		public int previousDistance
		{
			get
			{
				return (int)(this.m_PrevState & 127);
			}
		}

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeFieldInfoPtr_m_Index;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevState;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeFieldInfoPtr_m_ThisState;

		// Token: 0x04000443 RID: 1091
		[FieldOffset(0)]
		public int m_Index;

		// Token: 0x04000444 RID: 1092
		[FieldOffset(4)]
		public byte m_PrevState;

		// Token: 0x04000445 RID: 1093
		[FieldOffset(5)]
		public byte m_ThisState;

		// Token: 0x04000446 RID: 1094
		public const byte kIsVisibleMask = 128;

		// Token: 0x04000447 RID: 1095
		public const byte kDistanceMask = 127;
	}
}
