using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.InteropServices;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.ComponentModel.Design
{
	// Token: 0x020002FE RID: 766
	[Serializable]
	public class CheckoutException : ExternalException
	{
		// Token: 0x06002C5C RID: 11356 RVA: 0x000DEB64 File Offset: 0x000DCD64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615230, XrefRangeEnd = 615231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CheckoutException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CheckoutException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CheckoutException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x000DEBB0 File Offset: 0x000DCDB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615231, XrefRangeEnd = 615232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CheckoutException(string message, int errorCode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CheckoutException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CheckoutException.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x000DEC28 File Offset: 0x000DCE28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CheckoutException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CheckoutException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CheckoutException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x000DECA8 File Offset: 0x000DCEA8
		// Note: this type is marked as 'beforefieldinit'.
		static CheckoutException()
		{
			Il2CppClassPointerStore<CheckoutException>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel.Design", "CheckoutException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CheckoutException>.NativeClassPtr);
			CheckoutException.NativeFieldInfoPtr_Canceled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CheckoutException>.NativeClassPtr, "Canceled");
			CheckoutException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CheckoutException>.NativeClassPtr, 100668638);
			CheckoutException.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CheckoutException>.NativeClassPtr, 100668639);
			CheckoutException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CheckoutException>.NativeClassPtr, 100668640);
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x000DE068 File Offset: 0x000DC268
		public CheckoutException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06002C61 RID: 11361 RVA: 0x000DED28 File Offset: 0x000DCF28
		// (set) Token: 0x06002C62 RID: 11362 RVA: 0x000DED53 File Offset: 0x000DCF53
		public unsafe static CheckoutException Canceled
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CheckoutException.NativeFieldInfoPtr_Canceled, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CheckoutException>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CheckoutException.NativeFieldInfoPtr_Canceled, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022AD RID: 8877
		private static readonly IntPtr NativeFieldInfoPtr_Canceled;

		// Token: 0x040022AE RID: 8878
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040022AF RID: 8879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

		// Token: 0x040022B0 RID: 8880
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
