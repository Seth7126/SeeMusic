using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.Interface
{
	// Token: 0x02000045 RID: 69
	public sealed class TlsException : Exception
	{
		// Token: 0x0600035C RID: 860 RVA: 0x00011B2C File Offset: 0x0000FD2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106389, XrefRangeEnd = 1106393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TlsException(Alert alert)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TlsException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(alert);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsException.NativeMethodInfoPtr__ctor_Public_Void_Alert_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00011B90 File Offset: 0x0000FD90
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1106398, RefRangeEnd = 1106401, XrefRangeStart = 1106393, XrefRangeEnd = 1106398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TlsException(Alert alert, string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TlsException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(alert);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsException.NativeMethodInfoPtr__ctor_Public_Void_Alert_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00011C0C File Offset: 0x0000FE0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1106409, RefRangeEnd = 1106411, XrefRangeStart = 1106401, XrefRangeEnd = 1106409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TlsException(AlertDescription description)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TlsException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref description;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsException.NativeMethodInfoPtr__ctor_Public_Void_AlertDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00011C6C File Offset: 0x0000FE6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106411, XrefRangeEnd = 1106417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TlsException(AlertDescription description, string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TlsException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref description;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsException.NativeMethodInfoPtr__ctor_Public_Void_AlertDescription_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00011CE4 File Offset: 0x0000FEE4
		// Note: this type is marked as 'beforefieldinit'.
		static TlsException()
		{
			Il2CppClassPointerStore<TlsException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Interface", "TlsException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TlsException>.NativeClassPtr);
			TlsException.NativeFieldInfoPtr_alert = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsException>.NativeClassPtr, "alert");
			TlsException.NativeMethodInfoPtr__ctor_Public_Void_Alert_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsException>.NativeClassPtr, 100663675);
			TlsException.NativeMethodInfoPtr__ctor_Public_Void_Alert_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsException>.NativeClassPtr, 100663676);
			TlsException.NativeMethodInfoPtr__ctor_Public_Void_AlertDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsException>.NativeClassPtr, 100663677);
			TlsException.NativeMethodInfoPtr__ctor_Public_Void_AlertDescription_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsException>.NativeClassPtr, 100663678);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00011D78 File Offset: 0x0000FF78
		public TlsException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00011D84 File Offset: 0x0000FF84
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00011DB8 File Offset: 0x0000FFB8
		public unsafe Alert alert
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsException.NativeFieldInfoPtr_alert);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Alert>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsException.NativeFieldInfoPtr_alert), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeFieldInfoPtr_alert;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Alert_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Alert_String_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AlertDescription_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AlertDescription_String_0;
	}
}
