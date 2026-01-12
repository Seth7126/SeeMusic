using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005D7 RID: 1495
	[Serializable]
	public sealed class AmbiguousMatchException : SystemException
	{
		// Token: 0x060045EE RID: 17902 RVA: 0x00177F70 File Offset: 0x00176170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339915, XrefRangeEnd = 1339918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmbiguousMatchException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmbiguousMatchException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbiguousMatchException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045EF RID: 17903 RVA: 0x00177FBC File Offset: 0x001761BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339919, RefRangeEnd = 1339920, XrefRangeStart = 1339918, XrefRangeEnd = 1339919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmbiguousMatchException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmbiguousMatchException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbiguousMatchException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060045F0 RID: 17904 RVA: 0x00178020 File Offset: 0x00176220
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmbiguousMatchException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmbiguousMatchException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbiguousMatchException.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045F1 RID: 17905 RVA: 0x001780A0 File Offset: 0x001762A0
		// Note: this type is marked as 'beforefieldinit'.
		static AmbiguousMatchException()
		{
			Il2CppClassPointerStore<AmbiguousMatchException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AmbiguousMatchException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AmbiguousMatchException>.NativeClassPtr);
			AmbiguousMatchException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbiguousMatchException>.NativeClassPtr, 100672510);
			AmbiguousMatchException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbiguousMatchException>.NativeClassPtr, 100672511);
			AmbiguousMatchException.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbiguousMatchException>.NativeClassPtr, 100672512);
		}

		// Token: 0x060045F2 RID: 17906 RVA: 0x0000B268 File Offset: 0x00009468
		public AmbiguousMatchException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003A06 RID: 14854
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003A07 RID: 14855
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04003A08 RID: 14856
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;
	}
}
