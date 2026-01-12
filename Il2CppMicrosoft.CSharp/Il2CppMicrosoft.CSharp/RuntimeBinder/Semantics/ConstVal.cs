using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200004D RID: 77
	public sealed class ConstVal : ValueType
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x0001B930 File Offset: 0x00019B30
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstVal(Object value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstVal>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr__ctor_Private_Void_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0001B998 File Offset: 0x00019B98
		public unsafe Object ObjectVal
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_ObjectVal_Public_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0001B9F4 File Offset: 0x00019BF4
		public unsafe bool BooleanVal
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 969775, RefRangeEnd = 969776, XrefRangeStart = 969769, XrefRangeEnd = 969775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_BooleanVal_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0001BA4C File Offset: 0x00019C4C
		public unsafe sbyte SByteVal
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 969782, RefRangeEnd = 969783, XrefRangeStart = 969776, XrefRangeEnd = 969782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_SByteVal_Public_get_SByte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0001BAA4 File Offset: 0x00019CA4
		public unsafe byte ByteVal
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 969789, RefRangeEnd = 969790, XrefRangeStart = 969783, XrefRangeEnd = 969789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_ByteVal_Public_get_Byte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x0001BAFC File Offset: 0x00019CFC
		public unsafe short Int16Val
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 969796, RefRangeEnd = 969797, XrefRangeStart = 969790, XrefRangeEnd = 969796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_Int16Val_Public_get_Int16_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0001BB54 File Offset: 0x00019D54
		public unsafe ushort UInt16Val
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 969803, RefRangeEnd = 969804, XrefRangeStart = 969797, XrefRangeEnd = 969803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_UInt16Val_Public_get_UInt16_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0001BBAC File Offset: 0x00019DAC
		public unsafe int Int32Val
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 969810, RefRangeEnd = 969813, XrefRangeStart = 969804, XrefRangeEnd = 969810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_Int32Val_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0001BC04 File Offset: 0x00019E04
		public unsafe uint UInt32Val
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 969819, RefRangeEnd = 969821, XrefRangeStart = 969813, XrefRangeEnd = 969819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_UInt32Val_Public_get_UInt32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0001BC5C File Offset: 0x00019E5C
		public unsafe long Int64Val
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 969827, RefRangeEnd = 969828, XrefRangeStart = 969821, XrefRangeEnd = 969827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_Int64Val_Public_get_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0001BCB4 File Offset: 0x00019EB4
		public unsafe ulong UInt64Val
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 969834, RefRangeEnd = 969836, XrefRangeStart = 969828, XrefRangeEnd = 969834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_UInt64Val_Public_get_UInt64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0001BD0C File Offset: 0x00019F0C
		public unsafe float SingleVal
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 969842, RefRangeEnd = 969843, XrefRangeStart = 969836, XrefRangeEnd = 969842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_SingleVal_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0001BD64 File Offset: 0x00019F64
		public unsafe double DoubleVal
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 969849, RefRangeEnd = 969851, XrefRangeStart = 969843, XrefRangeEnd = 969849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_DoubleVal_Public_get_Double_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0001BDBC File Offset: 0x00019FBC
		public unsafe Decimal DecimalVal
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 969857, RefRangeEnd = 969861, XrefRangeStart = 969851, XrefRangeEnd = 969857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_DecimalVal_Public_get_Decimal_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0001BE14 File Offset: 0x0001A014
		public unsafe char CharVal
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 969867, RefRangeEnd = 969868, XrefRangeStart = 969861, XrefRangeEnd = 969867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_CharVal_Public_get_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0001BE6C File Offset: 0x0001A06C
		public unsafe string StringVal
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 969874, RefRangeEnd = 969875, XrefRangeStart = 969868, XrefRangeEnd = 969874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_StringVal_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0001BEBC File Offset: 0x0001A0BC
		public unsafe bool IsNullRef
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 969878, RefRangeEnd = 969879, XrefRangeStart = 969875, XrefRangeEnd = 969878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_get_IsNullRef_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001BF14 File Offset: 0x0001A114
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 969881, RefRangeEnd = 969882, XrefRangeStart = 969879, XrefRangeEnd = 969881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsZero(ConstValKind kind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_IsZero_Public_Boolean_ConstValKind_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0001BF7C File Offset: 0x0001A17C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 969900, RefRangeEnd = 969901, XrefRangeStart = 969882, XrefRangeEnd = 969900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T SpecialUnbox<T>(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.MethodInfoStoreGeneric_SpecialUnbox_Private_Static_T_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0001BFD4 File Offset: 0x0001A1D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 969912, RefRangeEnd = 969913, XrefRangeStart = 969901, XrefRangeEnd = 969912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDefault(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_IsDefault_Private_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0001C02C File Offset: 0x0001A22C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 969922, RefRangeEnd = 969924, XrefRangeStart = 969913, XrefRangeEnd = 969922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal GetDefaultValue(ConstValKind kind)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_GetDefaultValue_Public_Static_ConstVal_ConstValKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001C07C File Offset: 0x0001A27C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 969932, RefRangeEnd = 969934, XrefRangeStart = 969924, XrefRangeEnd = 969932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal Get(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0001C0CC File Offset: 0x0001A2CC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 969943, RefRangeEnd = 969953, XrefRangeStart = 969934, XrefRangeEnd = 969943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal Get(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001C11C File Offset: 0x0001A31C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 969957, RefRangeEnd = 969961, XrefRangeStart = 969953, XrefRangeEnd = 969957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal Get(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001C16C File Offset: 0x0001A36C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 969965, RefRangeEnd = 969966, XrefRangeStart = 969961, XrefRangeEnd = 969965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal Get(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0001C1BC File Offset: 0x0001A3BC
		[CallerCount(89)]
		[CachedScanResults(RefRangeStart = 969967, RefRangeEnd = 970056, XrefRangeStart = 969966, XrefRangeEnd = 969967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal Get(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001C210 File Offset: 0x0001A410
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970060, RefRangeEnd = 970062, XrefRangeStart = 970056, XrefRangeEnd = 970060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal Get(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0001C260 File Offset: 0x0001A460
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 970066, RefRangeEnd = 970069, XrefRangeStart = 970062, XrefRangeEnd = 970066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal Get(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0001C2B0 File Offset: 0x0001A4B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 970073, RefRangeEnd = 970076, XrefRangeStart = 970069, XrefRangeEnd = 970073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal Get(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001C300 File Offset: 0x0001A500
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970080, RefRangeEnd = 970082, XrefRangeStart = 970076, XrefRangeEnd = 970080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal Get(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0001C350 File Offset: 0x0001A550
		[CallerCount(89)]
		[CachedScanResults(RefRangeStart = 969967, RefRangeEnd = 970056, XrefRangeStart = 969967, XrefRangeEnd = 970056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstVal Get(Object p)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0001C3A4 File Offset: 0x0001A5A4
		// Note: this type is marked as 'beforefieldinit'.
		static ConstVal()
		{
			Il2CppClassPointerStore<ConstVal>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ConstVal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConstVal>.NativeClassPtr);
			ConstVal.NativeFieldInfoPtr_s_false = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, "s_false");
			ConstVal.NativeFieldInfoPtr_s_true = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, "s_true");
			ConstVal.NativeFieldInfoPtr_s_zeroInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, "s_zeroInt32");
			ConstVal.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, "<ObjectVal>k__BackingField");
			ConstVal.NativeMethodInfoPtr__ctor_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663890);
			ConstVal.NativeMethodInfoPtr_get_ObjectVal_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663891);
			ConstVal.NativeMethodInfoPtr_get_BooleanVal_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663892);
			ConstVal.NativeMethodInfoPtr_get_SByteVal_Public_get_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663893);
			ConstVal.NativeMethodInfoPtr_get_ByteVal_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663894);
			ConstVal.NativeMethodInfoPtr_get_Int16Val_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663895);
			ConstVal.NativeMethodInfoPtr_get_UInt16Val_Public_get_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663896);
			ConstVal.NativeMethodInfoPtr_get_Int32Val_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663897);
			ConstVal.NativeMethodInfoPtr_get_UInt32Val_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663898);
			ConstVal.NativeMethodInfoPtr_get_Int64Val_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663899);
			ConstVal.NativeMethodInfoPtr_get_UInt64Val_Public_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663900);
			ConstVal.NativeMethodInfoPtr_get_SingleVal_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663901);
			ConstVal.NativeMethodInfoPtr_get_DoubleVal_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663902);
			ConstVal.NativeMethodInfoPtr_get_DecimalVal_Public_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663903);
			ConstVal.NativeMethodInfoPtr_get_CharVal_Public_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663904);
			ConstVal.NativeMethodInfoPtr_get_StringVal_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663905);
			ConstVal.NativeMethodInfoPtr_get_IsNullRef_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663906);
			ConstVal.NativeMethodInfoPtr_IsZero_Public_Boolean_ConstValKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663907);
			ConstVal.NativeMethodInfoPtr_SpecialUnbox_Private_Static_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663908);
			ConstVal.NativeMethodInfoPtr_IsDefault_Private_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663909);
			ConstVal.NativeMethodInfoPtr_GetDefaultValue_Public_Static_ConstVal_ConstValKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663910);
			ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663911);
			ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663912);
			ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663913);
			ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663914);
			ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663915);
			ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663916);
			ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663917);
			ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663918);
			ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663919);
			ConstVal.NativeMethodInfoPtr_Get_Public_Static_ConstVal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, 100663920);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00002218 File Offset: 0x00000418
		public ConstVal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0001C690 File Offset: 0x0001A890
		public ConstVal()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstVal>.NativeClassPtr))
		{
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x0001C6A4 File Offset: 0x0001A8A4
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x0001C6CF File Offset: 0x0001A8CF
		public unsafe static Object s_false
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConstVal.NativeFieldInfoPtr_s_false, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConstVal.NativeFieldInfoPtr_s_false, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0001C6E4 File Offset: 0x0001A8E4
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x0001C70F File Offset: 0x0001A90F
		public unsafe static Object s_true
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConstVal.NativeFieldInfoPtr_s_true, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConstVal.NativeFieldInfoPtr_s_true, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0001C724 File Offset: 0x0001A924
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x0001C74F File Offset: 0x0001A94F
		public unsafe static Object s_zeroInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConstVal.NativeFieldInfoPtr_s_zeroInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConstVal.NativeFieldInfoPtr_s_zeroInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0001C764 File Offset: 0x0001A964
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x0001C798 File Offset: 0x0001A998
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstVal.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstVal.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000471 RID: 1137
		private static readonly IntPtr NativeFieldInfoPtr_s_false;

		// Token: 0x04000472 RID: 1138
		private static readonly IntPtr NativeFieldInfoPtr_s_true;

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeFieldInfoPtr_s_zeroInt32;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Object_0;

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectVal_Public_get_Object_0;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeMethodInfoPtr_get_BooleanVal_Public_get_Boolean_0;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeMethodInfoPtr_get_SByteVal_Public_get_SByte_0;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeMethodInfoPtr_get_ByteVal_Public_get_Byte_0;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeMethodInfoPtr_get_Int16Val_Public_get_Int16_0;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeMethodInfoPtr_get_UInt16Val_Public_get_UInt16_0;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeMethodInfoPtr_get_Int32Val_Public_get_Int32_0;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeMethodInfoPtr_get_UInt32Val_Public_get_UInt32_0;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeMethodInfoPtr_get_Int64Val_Public_get_Int64_0;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeMethodInfoPtr_get_UInt64Val_Public_get_UInt64_0;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeMethodInfoPtr_get_SingleVal_Public_get_Single_0;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeMethodInfoPtr_get_DoubleVal_Public_get_Double_0;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeMethodInfoPtr_get_DecimalVal_Public_get_Decimal_0;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeMethodInfoPtr_get_CharVal_Public_get_Char_0;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeMethodInfoPtr_get_StringVal_Public_get_String_0;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNullRef_Public_get_Boolean_0;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeMethodInfoPtr_IsZero_Public_Boolean_ConstValKind_0;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeMethodInfoPtr_SpecialUnbox_Private_Static_T_Object_0;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeMethodInfoPtr_IsDefault_Private_Static_Boolean_Object_0;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultValue_Public_Static_ConstVal_ConstValKind_0;

		// Token: 0x0400048A RID: 1162
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ConstVal_Boolean_0;

		// Token: 0x0400048B RID: 1163
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ConstVal_Int32_0;

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ConstVal_UInt32_0;

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ConstVal_Decimal_0;

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ConstVal_String_0;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ConstVal_Single_0;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ConstVal_Double_0;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ConstVal_Int64_0;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ConstVal_UInt64_0;

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_ConstVal_Object_0;

		// Token: 0x0200004E RID: 78
		private sealed class MethodInfoStoreGeneric_SpecialUnbox_Private_Static_T_Object_0<T>
		{
			// Token: 0x04000494 RID: 1172
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstVal.NativeMethodInfoPtr_SpecialUnbox_Private_Static_T_Object_0, Il2CppClassPointerStore<ConstVal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
