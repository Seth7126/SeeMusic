using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000571 RID: 1393
	public static class FormattableStringFactory : Object
	{
		// Token: 0x0600432E RID: 17198 RVA: 0x0016B588 File Offset: 0x00169788
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1336243, RefRangeEnd = 1336258, XrefRangeStart = 1336237, XrefRangeEnd = 1336243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FormattableString Create(string format, Il2CppReferenceArray<Object> arguments = null)
		{
			if (arguments == null)
			{
				arguments = new Il2CppReferenceArray<Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormattableStringFactory.NativeMethodInfoPtr_Create_Public_Static_FormattableString_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FormattableString>(intPtr3) : null;
		}

		// Token: 0x0600432F RID: 17199 RVA: 0x0016B613 File Offset: 0x00169813
		public static FormattableString Create(string format, params Object[] arguments)
		{
			return FormattableStringFactory.Create(format, new Il2CppReferenceArray<Object>(arguments));
		}

		// Token: 0x06004330 RID: 17200 RVA: 0x0016B627 File Offset: 0x00169827
		// Note: this type is marked as 'beforefieldinit'.
		static FormattableStringFactory()
		{
			Il2CppClassPointerStore<FormattableStringFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "FormattableStringFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FormattableStringFactory>.NativeClassPtr);
			FormattableStringFactory.NativeMethodInfoPtr_Create_Public_Static_FormattableString_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormattableStringFactory>.NativeClassPtr, 100672224);
		}

		// Token: 0x06004331 RID: 17201 RVA: 0x0000215C File Offset: 0x0000035C
		public FormattableStringFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003842 RID: 14402
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_FormattableString_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x02000572 RID: 1394
		public sealed class ConcreteFormattableString : FormattableString
		{
			// Token: 0x06004332 RID: 17202 RVA: 0x0016B660 File Offset: 0x00169860
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 577527, RefRangeEnd = 577530, XrefRangeStart = 577527, XrefRangeEnd = 577530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConcreteFormattableString(string format, Il2CppReferenceArray<Object> arguments)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr__ctor_Internal_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000FF7 RID: 4087
			// (get) Token: 0x06004333 RID: 17203 RVA: 0x0016B6DC File Offset: 0x001698DC
			public unsafe override string Format
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr_get_Format_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06004334 RID: 17204 RVA: 0x0016B728 File Offset: 0x00169928
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Il2CppReferenceArray<Object> GetArguments()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr_GetArguments_Public_Virtual_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}

			// Token: 0x17000FF8 RID: 4088
			// (get) Token: 0x06004335 RID: 17205 RVA: 0x0016B780 File Offset: 0x00169980
			public unsafe override int ArgumentCount
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 43162, RefRangeEnd = 43173, XrefRangeStart = 43162, XrefRangeEnd = 43173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004336 RID: 17206 RVA: 0x0016B7D0 File Offset: 0x001699D0
			[CallerCount(0)]
			public unsafe override Object GetArgument(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr_GetArgument_Public_Virtual_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06004337 RID: 17207 RVA: 0x0016B838 File Offset: 0x00169A38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336236, XrefRangeEnd = 1336237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString(IFormatProvider formatProvider)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr_ToString_Public_Virtual_String_IFormatProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06004338 RID: 17208 RVA: 0x0016B89C File Offset: 0x00169A9C
			// Note: this type is marked as 'beforefieldinit'.
			static ConcreteFormattableString()
			{
				Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FormattableStringFactory>.NativeClassPtr, "ConcreteFormattableString");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr);
				FormattableStringFactory.ConcreteFormattableString.NativeFieldInfoPtr__format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr, "_format");
				FormattableStringFactory.ConcreteFormattableString.NativeFieldInfoPtr__arguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr, "_arguments");
				FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr__ctor_Internal_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr, 100672225);
				FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr_get_Format_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr, 100672226);
				FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr_GetArguments_Public_Virtual_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr, 100672227);
				FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr, 100672228);
				FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr_GetArgument_Public_Virtual_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr, 100672229);
				FormattableStringFactory.ConcreteFormattableString.NativeMethodInfoPtr_ToString_Public_Virtual_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormattableStringFactory.ConcreteFormattableString>.NativeClassPtr, 100672230);
			}

			// Token: 0x06004339 RID: 17209 RVA: 0x0016B967 File Offset: 0x00169B67
			public ConcreteFormattableString(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000FF5 RID: 4085
			// (get) Token: 0x0600433A RID: 17210 RVA: 0x0016B970 File Offset: 0x00169B70
			// (set) Token: 0x0600433B RID: 17211 RVA: 0x0016B999 File Offset: 0x00169B99
			public unsafe string _format
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FormattableStringFactory.ConcreteFormattableString.NativeFieldInfoPtr__format);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FormattableStringFactory.ConcreteFormattableString.NativeFieldInfoPtr__format), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000FF6 RID: 4086
			// (get) Token: 0x0600433C RID: 17212 RVA: 0x0016B9C0 File Offset: 0x00169BC0
			// (set) Token: 0x0600433D RID: 17213 RVA: 0x0016B9F4 File Offset: 0x00169BF4
			public unsafe Il2CppReferenceArray<Object> _arguments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FormattableStringFactory.ConcreteFormattableString.NativeFieldInfoPtr__arguments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FormattableStringFactory.ConcreteFormattableString.NativeFieldInfoPtr__arguments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04003843 RID: 14403
			private static readonly IntPtr NativeFieldInfoPtr__format;

			// Token: 0x04003844 RID: 14404
			private static readonly IntPtr NativeFieldInfoPtr__arguments;

			// Token: 0x04003845 RID: 14405
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Il2CppReferenceArray_1_Object_0;

			// Token: 0x04003846 RID: 14406
			private static readonly IntPtr NativeMethodInfoPtr_get_Format_Public_Virtual_get_String_0;

			// Token: 0x04003847 RID: 14407
			private static readonly IntPtr NativeMethodInfoPtr_GetArguments_Public_Virtual_Il2CppReferenceArray_1_Object_0;

			// Token: 0x04003848 RID: 14408
			private static readonly IntPtr NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_get_Int32_0;

			// Token: 0x04003849 RID: 14409
			private static readonly IntPtr NativeMethodInfoPtr_GetArgument_Public_Virtual_Object_Int32_0;

			// Token: 0x0400384A RID: 14410
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_IFormatProvider_0;
		}
	}
}
