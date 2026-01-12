using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000159 RID: 345
	public sealed class ReloadAttribute : Attribute
	{
		// Token: 0x06001105 RID: 4357 RVA: 0x0005384C File Offset: 0x00051A4C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReloadAttribute(Il2CppStringArray paths, ReloadAttribute.Package package = ReloadAttribute.Package.Root)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReloadAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref package;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReloadAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_Package_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x000538C4 File Offset: 0x00051AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937180, XrefRangeEnd = 937190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReloadAttribute(string path, ReloadAttribute.Package package = ReloadAttribute.Package.Root)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReloadAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref package;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReloadAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Package_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0005393C File Offset: 0x00051B3C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReloadAttribute(string pathFormat, int rangeMin, int rangeMax, ReloadAttribute.Package package = ReloadAttribute.Package.Root)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReloadAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pathFormat);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref package;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReloadAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Package_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x000539D8 File Offset: 0x00051BD8
		// Note: this type is marked as 'beforefieldinit'.
		static ReloadAttribute()
		{
			Il2CppClassPointerStore<ReloadAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ReloadAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReloadAttribute>.NativeClassPtr);
			ReloadAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_Package_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReloadAttribute>.NativeClassPtr, 100665126);
			ReloadAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Package_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReloadAttribute>.NativeClassPtr, 100665127);
			ReloadAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Package_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReloadAttribute>.NativeClassPtr, 100665128);
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x000020D4 File Offset: 0x000002D4
		public ReloadAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C9F RID: 3231
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_Package_0;

		// Token: 0x04000CA0 RID: 3232
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Package_0;

		// Token: 0x04000CA1 RID: 3233
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Package_0;

		// Token: 0x0200015A RID: 346
		public enum Package
		{
			// Token: 0x04000CA3 RID: 3235
			Builtin,
			// Token: 0x04000CA4 RID: 3236
			Root
		}
	}
}
