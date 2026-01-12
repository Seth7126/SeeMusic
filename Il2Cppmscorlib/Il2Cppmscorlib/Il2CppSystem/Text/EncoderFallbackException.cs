using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Text
{
	// Token: 0x02000350 RID: 848
	[Serializable]
	public sealed class EncoderFallbackException : ArgumentException
	{
		// Token: 0x060027C2 RID: 10178 RVA: 0x000E3584 File Offset: 0x000E1784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1303173, XrefRangeEnd = 1303176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncoderFallbackException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncoderFallbackException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027C3 RID: 10179 RVA: 0x000E35D0 File Offset: 0x000E17D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1303177, RefRangeEnd = 1303178, XrefRangeStart = 1303176, XrefRangeEnd = 1303177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncoderFallbackException(string message, char charUnknown, int index)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charUnknown;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncoderFallbackException.NativeMethodInfoPtr__ctor_Internal_Void_String_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027C4 RID: 10180 RVA: 0x000E3658 File Offset: 0x000E1858
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1303186, RefRangeEnd = 1303187, XrefRangeStart = 1303178, XrefRangeEnd = 1303186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncoderFallbackException(string message, char charUnknownHigh, char charUnknownLow, int index)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charUnknownHigh;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charUnknownLow;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncoderFallbackException.NativeMethodInfoPtr__ctor_Internal_Void_String_Char_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x000E36F4 File Offset: 0x000E18F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncoderFallbackException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncoderFallbackException.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x000E3774 File Offset: 0x000E1974
		// Note: this type is marked as 'beforefieldinit'.
		static EncoderFallbackException()
		{
			Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Text", "EncoderFallbackException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr);
			EncoderFallbackException.NativeFieldInfoPtr__charUnknown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr, "_charUnknown");
			EncoderFallbackException.NativeFieldInfoPtr__charUnknownHigh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr, "_charUnknownHigh");
			EncoderFallbackException.NativeFieldInfoPtr__charUnknownLow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr, "_charUnknownLow");
			EncoderFallbackException.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr, "_index");
			EncoderFallbackException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr, 100669041);
			EncoderFallbackException.NativeMethodInfoPtr__ctor_Internal_Void_String_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr, 100669042);
			EncoderFallbackException.NativeMethodInfoPtr__ctor_Internal_Void_String_Char_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr, 100669043);
			EncoderFallbackException.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncoderFallbackException>.NativeClassPtr, 100669044);
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x00030C94 File Offset: 0x0002EE94
		public EncoderFallbackException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060027C8 RID: 10184 RVA: 0x000E3844 File Offset: 0x000E1A44
		// (set) Token: 0x060027C9 RID: 10185 RVA: 0x000E386C File Offset: 0x000E1A6C
		public unsafe char _charUnknown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderFallbackException.NativeFieldInfoPtr__charUnknown);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderFallbackException.NativeFieldInfoPtr__charUnknown)) = value;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x060027CA RID: 10186 RVA: 0x000E3890 File Offset: 0x000E1A90
		// (set) Token: 0x060027CB RID: 10187 RVA: 0x000E38B8 File Offset: 0x000E1AB8
		public unsafe char _charUnknownHigh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderFallbackException.NativeFieldInfoPtr__charUnknownHigh);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderFallbackException.NativeFieldInfoPtr__charUnknownHigh)) = value;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x060027CC RID: 10188 RVA: 0x000E38DC File Offset: 0x000E1ADC
		// (set) Token: 0x060027CD RID: 10189 RVA: 0x000E3904 File Offset: 0x000E1B04
		public unsafe char _charUnknownLow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderFallbackException.NativeFieldInfoPtr__charUnknownLow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderFallbackException.NativeFieldInfoPtr__charUnknownLow)) = value;
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x060027CE RID: 10190 RVA: 0x000E3928 File Offset: 0x000E1B28
		// (set) Token: 0x060027CF RID: 10191 RVA: 0x000E3950 File Offset: 0x000E1B50
		public unsafe int _index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderFallbackException.NativeFieldInfoPtr__index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EncoderFallbackException.NativeFieldInfoPtr__index)) = value;
			}
		}

		// Token: 0x04002405 RID: 9221
		private static readonly IntPtr NativeFieldInfoPtr__charUnknown;

		// Token: 0x04002406 RID: 9222
		private static readonly IntPtr NativeFieldInfoPtr__charUnknownHigh;

		// Token: 0x04002407 RID: 9223
		private static readonly IntPtr NativeFieldInfoPtr__charUnknownLow;

		// Token: 0x04002408 RID: 9224
		private static readonly IntPtr NativeFieldInfoPtr__index;

		// Token: 0x04002409 RID: 9225
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400240A RID: 9226
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Char_Int32_0;

		// Token: 0x0400240B RID: 9227
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Char_Char_Int32_0;

		// Token: 0x0400240C RID: 9228
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;
	}
}
