using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200022D RID: 557
	[StructLayout(2)]
	public struct RenderInstancedDataLayout
	{
		// Token: 0x06000B46 RID: 2886 RVA: 0x00023B30 File Offset: 0x00021D30
		// Note: this type is marked as 'beforefieldinit'.
		static RenderInstancedDataLayout()
		{
			Il2CppClassPointerStore<RenderInstancedDataLayout>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "RenderInstancedDataLayout");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderInstancedDataLayout>.NativeClassPtr);
			RenderInstancedDataLayout.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderInstancedDataLayout>.NativeClassPtr, "<size>k__BackingField");
			RenderInstancedDataLayout.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderInstancedDataLayout>.NativeClassPtr, "<offsetObjectToWorld>k__BackingField");
			RenderInstancedDataLayout.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderInstancedDataLayout>.NativeClassPtr, "<offsetPrevObjectToWorld>k__BackingField");
			RenderInstancedDataLayout.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderInstancedDataLayout>.NativeClassPtr, "<offsetRenderingLayerMask>k__BackingField");
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00023BB0 File Offset: 0x00021DB0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RenderInstancedDataLayout>.NativeClassPtr, ref this));
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x0000386C File Offset: 0x00001A6C
		public int size
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0000386C File Offset: 0x00001A6C
		public int offsetObjectToWorld
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x0000386C File Offset: 0x00001A6C
		public int offsetPrevObjectToWorld
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x0000386C File Offset: 0x00001A6C
		public int offsetRenderingLayerMask
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04000697 RID: 1687
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000698 RID: 1688
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04000699 RID: 1689
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x0400069A RID: 1690
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

		// Token: 0x0400069B RID: 1691
		[FieldOffset(0)]
		public readonly int field_Private_Int32_0;

		// Token: 0x0400069C RID: 1692
		[FieldOffset(4)]
		public readonly int field_Private_Int32_1;

		// Token: 0x0400069D RID: 1693
		[FieldOffset(8)]
		public readonly int field_Private_Int32_2;

		// Token: 0x0400069E RID: 1694
		[FieldOffset(12)]
		public readonly int field_Private_Int32_3;
	}
}
