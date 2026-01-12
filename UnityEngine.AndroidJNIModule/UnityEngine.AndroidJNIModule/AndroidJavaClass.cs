using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000019 RID: 25
	public class AndroidJavaClass : AndroidJavaObject
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00004AEC File Offset: 0x00002CEC
		[CallerCount(37)]
		[CachedScanResults(RefRangeStart = 1149205, RefRangeEnd = 1149242, XrefRangeStart = 1149185, XrefRangeEnd = 1149205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaClass(string className)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaClass>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaClass.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004B50 File Offset: 0x00002D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1149242, XrefRangeEnd = 1149279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _AndroidJavaClass(string className)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaClass.NativeMethodInfoPtr__AndroidJavaClass_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004BAC File Offset: 0x00002DAC
		// Note: this type is marked as 'beforefieldinit'.
		static AndroidJavaClass()
		{
			Il2CppClassPointerStore<AndroidJavaClass>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AndroidJNIModule.dll", "UnityEngine", "AndroidJavaClass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndroidJavaClass>.NativeClassPtr);
			AndroidJavaClass.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaClass>.NativeClassPtr, 100663359);
			AndroidJavaClass.NativeMethodInfoPtr__AndroidJavaClass_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaClass>.NativeClassPtr, 100663360);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004C04 File Offset: 0x00002E04
		public AndroidJavaClass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr__AndroidJavaClass_Private_Void_String_0;
	}
}
