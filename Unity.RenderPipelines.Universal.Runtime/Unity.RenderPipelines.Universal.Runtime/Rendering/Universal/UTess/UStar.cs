using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001DF RID: 479
	public sealed class UStar : ValueType
	{
		// Token: 0x06002008 RID: 8200 RVA: 0x0008AE78 File Offset: 0x00089078
		// Note: this type is marked as 'beforefieldinit'.
		static UStar()
		{
			Il2CppClassPointerStore<UStar>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "UStar");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UStar>.NativeClassPtr);
			UStar.NativeFieldInfoPtr_points = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UStar>.NativeClassPtr, "points");
			UStar.NativeFieldInfoPtr_pointCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UStar>.NativeClassPtr, "pointCount");
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x0001105C File Offset: 0x0000F25C
		public UStar(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x0008AED0 File Offset: 0x000890D0
		public UStar()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UStar>.NativeClassPtr))
		{
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x0600200B RID: 8203 RVA: 0x0008AEE4 File Offset: 0x000890E4
		// (set) Token: 0x0600200C RID: 8204 RVA: 0x0008AF16 File Offset: 0x00089116
		public ArraySlice<int> points
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UStar.NativeFieldInfoPtr_points);
				return new ArraySlice<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ArraySlice<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UStar.NativeFieldInfoPtr_points), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ArraySlice<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x0600200D RID: 8205 RVA: 0x0008AF4C File Offset: 0x0008914C
		// (set) Token: 0x0600200E RID: 8206 RVA: 0x0008AF74 File Offset: 0x00089174
		public unsafe int pointCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UStar.NativeFieldInfoPtr_pointCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UStar.NativeFieldInfoPtr_pointCount)) = value;
			}
		}

		// Token: 0x0400164F RID: 5711
		private static readonly IntPtr NativeFieldInfoPtr_points;

		// Token: 0x04001650 RID: 5712
		private static readonly IntPtr NativeFieldInfoPtr_pointCount;
	}
}
