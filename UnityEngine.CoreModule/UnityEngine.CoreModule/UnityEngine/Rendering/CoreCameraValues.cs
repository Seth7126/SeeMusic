using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008C9 RID: 2249
	[StructLayout(2)]
	public struct CoreCameraValues
	{
		// Token: 0x06002E28 RID: 11816 RVA: 0x000932AC File Offset: 0x000914AC
		[CallerCount(0)]
		public unsafe bool Equals(CoreCameraValues other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreCameraValues.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CoreCameraValues_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x00093300 File Offset: 0x00091500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843199, XrefRangeEnd = 843202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreCameraValues.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x00093358 File Offset: 0x00091558
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreCameraValues.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x0009339C File Offset: 0x0009159C
		// Note: this type is marked as 'beforefieldinit'.
		static CoreCameraValues()
		{
			Il2CppClassPointerStore<CoreCameraValues>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "CoreCameraValues");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreCameraValues>.NativeClassPtr);
			CoreCameraValues.NativeFieldInfoPtr_filterMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreCameraValues>.NativeClassPtr, "filterMode");
			CoreCameraValues.NativeFieldInfoPtr_cullingMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreCameraValues>.NativeClassPtr, "cullingMask");
			CoreCameraValues.NativeFieldInfoPtr_instanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreCameraValues>.NativeClassPtr, "instanceID");
			CoreCameraValues.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CoreCameraValues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreCameraValues>.NativeClassPtr, 100666614);
			CoreCameraValues.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreCameraValues>.NativeClassPtr, 100666615);
			CoreCameraValues.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreCameraValues>.NativeClassPtr, 100666616);
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x00093444 File Offset: 0x00091644
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CoreCameraValues>.NativeClassPtr, ref this));
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x00093458 File Offset: 0x00091658
		public static bool operator ==(CoreCameraValues left, CoreCameraValues right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002E2E RID: 11822 RVA: 0x00093474 File Offset: 0x00091674
		public static bool operator !=(CoreCameraValues left, CoreCameraValues right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001C28 RID: 7208
		private static readonly IntPtr NativeFieldInfoPtr_filterMode;

		// Token: 0x04001C29 RID: 7209
		private static readonly IntPtr NativeFieldInfoPtr_cullingMask;

		// Token: 0x04001C2A RID: 7210
		private static readonly IntPtr NativeFieldInfoPtr_instanceID;

		// Token: 0x04001C2B RID: 7211
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CoreCameraValues_0;

		// Token: 0x04001C2C RID: 7212
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001C2D RID: 7213
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001C2E RID: 7214
		[FieldOffset(0)]
		public int filterMode;

		// Token: 0x04001C2F RID: 7215
		[FieldOffset(4)]
		public uint cullingMask;

		// Token: 0x04001C30 RID: 7216
		[FieldOffset(8)]
		public int instanceID;
	}
}
