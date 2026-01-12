using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001DE RID: 478
	public sealed class UHull : ValueType
	{
		// Token: 0x06001FF7 RID: 8183 RVA: 0x0008AB5C File Offset: 0x00088D5C
		// Note: this type is marked as 'beforefieldinit'.
		static UHull()
		{
			Il2CppClassPointerStore<UHull>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "UHull");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UHull>.NativeClassPtr);
			UHull.NativeFieldInfoPtr_a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UHull>.NativeClassPtr, "a");
			UHull.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UHull>.NativeClassPtr, "b");
			UHull.NativeFieldInfoPtr_idx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UHull>.NativeClassPtr, "idx");
			UHull.NativeFieldInfoPtr_ilarray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UHull>.NativeClassPtr, "ilarray");
			UHull.NativeFieldInfoPtr_ilcount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UHull>.NativeClassPtr, "ilcount");
			UHull.NativeFieldInfoPtr_iuarray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UHull>.NativeClassPtr, "iuarray");
			UHull.NativeFieldInfoPtr_iucount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UHull>.NativeClassPtr, "iucount");
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x0001105C File Offset: 0x0000F25C
		public UHull(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x0008AC18 File Offset: 0x00088E18
		public UHull()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UHull>.NativeClassPtr))
		{
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06001FFA RID: 8186 RVA: 0x0008AC2C File Offset: 0x00088E2C
		// (set) Token: 0x06001FFB RID: 8187 RVA: 0x0008AC54 File Offset: 0x00088E54
		public unsafe float2 a
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_a);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_a)) = value;
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06001FFC RID: 8188 RVA: 0x0008AC78 File Offset: 0x00088E78
		// (set) Token: 0x06001FFD RID: 8189 RVA: 0x0008ACA0 File Offset: 0x00088EA0
		public unsafe float2 b
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_b);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_b)) = value;
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06001FFE RID: 8190 RVA: 0x0008ACC4 File Offset: 0x00088EC4
		// (set) Token: 0x06001FFF RID: 8191 RVA: 0x0008ACEC File Offset: 0x00088EEC
		public unsafe int idx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_idx);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_idx)) = value;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06002000 RID: 8192 RVA: 0x0008AD10 File Offset: 0x00088F10
		// (set) Token: 0x06002001 RID: 8193 RVA: 0x0008AD42 File Offset: 0x00088F42
		public ArraySlice<int> ilarray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_ilarray);
				return new ArraySlice<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ArraySlice<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_ilarray), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ArraySlice<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06002002 RID: 8194 RVA: 0x0008AD78 File Offset: 0x00088F78
		// (set) Token: 0x06002003 RID: 8195 RVA: 0x0008ADA0 File Offset: 0x00088FA0
		public unsafe int ilcount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_ilcount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_ilcount)) = value;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06002004 RID: 8196 RVA: 0x0008ADC4 File Offset: 0x00088FC4
		// (set) Token: 0x06002005 RID: 8197 RVA: 0x0008ADF6 File Offset: 0x00088FF6
		public ArraySlice<int> iuarray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_iuarray);
				return new ArraySlice<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ArraySlice<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_iuarray), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ArraySlice<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06002006 RID: 8198 RVA: 0x0008AE2C File Offset: 0x0008902C
		// (set) Token: 0x06002007 RID: 8199 RVA: 0x0008AE54 File Offset: 0x00089054
		public unsafe int iucount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_iucount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UHull.NativeFieldInfoPtr_iucount)) = value;
			}
		}

		// Token: 0x04001648 RID: 5704
		private static readonly IntPtr NativeFieldInfoPtr_a;

		// Token: 0x04001649 RID: 5705
		private static readonly IntPtr NativeFieldInfoPtr_b;

		// Token: 0x0400164A RID: 5706
		private static readonly IntPtr NativeFieldInfoPtr_idx;

		// Token: 0x0400164B RID: 5707
		private static readonly IntPtr NativeFieldInfoPtr_ilarray;

		// Token: 0x0400164C RID: 5708
		private static readonly IntPtr NativeFieldInfoPtr_ilcount;

		// Token: 0x0400164D RID: 5709
		private static readonly IntPtr NativeFieldInfoPtr_iuarray;

		// Token: 0x0400164E RID: 5710
		private static readonly IntPtr NativeFieldInfoPtr_iucount;
	}
}
