using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Data
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class RowNotInTableException : DataException
	{
		// Token: 0x0600024A RID: 586 RVA: 0x0000F5C8 File Offset: 0x0000D7C8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RowNotInTableException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RowNotInTableException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RowNotInTableException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000F648 File Offset: 0x0000D848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680374, XrefRangeEnd = 680377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RowNotInTableException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RowNotInTableException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RowNotInTableException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000F694 File Offset: 0x0000D894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680377, XrefRangeEnd = 680378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RowNotInTableException(string s)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RowNotInTableException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RowNotInTableException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000F6F8 File Offset: 0x0000D8F8
		// Note: this type is marked as 'beforefieldinit'.
		static RowNotInTableException()
		{
			Il2CppClassPointerStore<RowNotInTableException>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "RowNotInTableException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RowNotInTableException>.NativeClassPtr);
			RowNotInTableException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RowNotInTableException>.NativeClassPtr, 100663645);
			RowNotInTableException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RowNotInTableException>.NativeClassPtr, 100663646);
			RowNotInTableException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RowNotInTableException>.NativeClassPtr, 100663647);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000EC14 File Offset: 0x0000CE14
		public RowNotInTableException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
