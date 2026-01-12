using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Tilemaps
{
	// Token: 0x0200005B RID: 91
	public sealed class TileAnimationData : ValueType
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x00005180 File Offset: 0x00003380
		// Note: this type is marked as 'beforefieldinit'.
		static TileAnimationData()
		{
			Il2CppClassPointerStore<TileAnimationData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TilemapModule.dll", "UnityEngine.Tilemaps", "TileAnimationData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TileAnimationData>.NativeClassPtr);
			TileAnimationData.NativeFieldInfoPtr_m_AnimatedSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileAnimationData>.NativeClassPtr, "m_AnimatedSprites");
			TileAnimationData.NativeFieldInfoPtr_m_AnimationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileAnimationData>.NativeClassPtr, "m_AnimationSpeed");
			TileAnimationData.NativeFieldInfoPtr_m_AnimationStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileAnimationData>.NativeClassPtr, "m_AnimationStartTime");
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00004F90 File Offset: 0x00003190
		public TileAnimationData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000051EC File Offset: 0x000033EC
		public TileAnimationData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TileAnimationData>.NativeClassPtr))
		{
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00005200 File Offset: 0x00003400
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00005234 File Offset: 0x00003434
		public unsafe Il2CppReferenceArray<Sprite> m_AnimatedSprites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileAnimationData.NativeFieldInfoPtr_m_AnimatedSprites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileAnimationData.NativeFieldInfoPtr_m_AnimatedSprites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000525C File Offset: 0x0000345C
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00005284 File Offset: 0x00003484
		public unsafe float m_AnimationSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileAnimationData.NativeFieldInfoPtr_m_AnimationSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileAnimationData.NativeFieldInfoPtr_m_AnimationSpeed)) = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x000052A8 File Offset: 0x000034A8
		// (set) Token: 0x060001AA RID: 426 RVA: 0x000052D0 File Offset: 0x000034D0
		public unsafe float m_AnimationStartTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileAnimationData.NativeFieldInfoPtr_m_AnimationStartTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileAnimationData.NativeFieldInfoPtr_m_AnimationStartTime)) = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001AB RID: 427 RVA: 0x000052F4 File Offset: 0x000034F4
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000530C File Offset: 0x0000350C
		public Il2CppReferenceArray<Sprite> animatedSprites
		{
			get
			{
				return this.m_AnimatedSprites;
			}
			set
			{
				this.m_AnimatedSprites = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00005318 File Offset: 0x00003518
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00005330 File Offset: 0x00003530
		public float animationSpeed
		{
			get
			{
				return this.m_AnimationSpeed;
			}
			set
			{
				this.m_AnimationSpeed = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000533C File Offset: 0x0000353C
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00005354 File Offset: 0x00003554
		public float animationStartTime
		{
			get
			{
				return this.m_AnimationStartTime;
			}
			set
			{
				this.m_AnimationStartTime = value;
			}
		}

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr_m_AnimatedSprites;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeFieldInfoPtr_m_AnimationSpeed;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeFieldInfoPtr_m_AnimationStartTime;
	}
}
