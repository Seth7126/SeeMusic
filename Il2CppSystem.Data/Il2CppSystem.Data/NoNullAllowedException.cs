using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Data
{
	// Token: 0x02000029 RID: 41
	[Serializable]
	public class NoNullAllowedException : DataException
	{
		// Token: 0x06000240 RID: 576 RVA: 0x0000F290 File Offset: 0x0000D490
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoNullAllowedException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoNullAllowedException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoNullAllowedException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000F310 File Offset: 0x0000D510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680366, XrefRangeEnd = 680369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoNullAllowedException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoNullAllowedException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoNullAllowedException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000F35C File Offset: 0x0000D55C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680369, XrefRangeEnd = 680370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoNullAllowedException(string s)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoNullAllowedException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoNullAllowedException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000F3C0 File Offset: 0x0000D5C0
		// Note: this type is marked as 'beforefieldinit'.
		static NoNullAllowedException()
		{
			Il2CppClassPointerStore<NoNullAllowedException>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "NoNullAllowedException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoNullAllowedException>.NativeClassPtr);
			NoNullAllowedException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoNullAllowedException>.NativeClassPtr, 100663639);
			NoNullAllowedException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoNullAllowedException>.NativeClassPtr, 100663640);
			NoNullAllowedException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoNullAllowedException>.NativeClassPtr, 100663641);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000EC14 File Offset: 0x0000CE14
		public NoNullAllowedException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
