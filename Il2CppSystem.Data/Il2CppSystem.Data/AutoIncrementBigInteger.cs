using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Numerics;

namespace Il2CppSystem.Data
{
	// Token: 0x0200001C RID: 28
	public sealed class AutoIncrementBigInteger : AutoIncrementValue
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000B730 File Offset: 0x00009930
		// (set) Token: 0x0600018E RID: 398 RVA: 0x0000B788 File Offset: 0x00009988
		public unsafe override Object Current
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679532, XrefRangeEnd = 679535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_get_Current_Internal_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679535, XrefRangeEnd = 679541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_set_Current_Internal_Virtual_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000B7E4 File Offset: 0x000099E4
		public unsafe override Type DataType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679541, XrefRangeEnd = 679547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_get_DataType_Internal_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000B83C File Offset: 0x00009A3C
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0000B88C File Offset: 0x00009A8C
		public unsafe override long Seed
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_get_Seed_Internal_Virtual_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679547, XrefRangeEnd = 679559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_set_Seed_Internal_Virtual_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000B8E0 File Offset: 0x00009AE0
		// (set) Token: 0x06000193 RID: 403 RVA: 0x0000B930 File Offset: 0x00009B30
		public unsafe override long Step
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679559, XrefRangeEnd = 679563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_get_Step_Internal_Virtual_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679563, XrefRangeEnd = 679580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_set_Step_Internal_Virtual_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000B984 File Offset: 0x00009B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679580, XrefRangeEnd = 679585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MoveAfter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_MoveAfter_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000B9C8 File Offset: 0x00009BC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679585, XrefRangeEnd = 679587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetCurrent(Object value, IFormatProvider formatProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_SetCurrent_Internal_Virtual_Void_Object_IFormatProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000BA3C File Offset: 0x00009C3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679587, XrefRangeEnd = 679595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetCurrentAndIncrement(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_SetCurrentAndIncrement_Internal_Virtual_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000BA98 File Offset: 0x00009C98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679602, RefRangeEnd = 679604, XrefRangeStart = 679595, XrefRangeEnd = 679602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool BoundaryCheck(BigInteger value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr_BoundaryCheck_Private_Boolean_BigInteger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000BB04 File Offset: 0x00009D04
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 679610, RefRangeEnd = 679613, XrefRangeStart = 679604, XrefRangeEnd = 679610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AutoIncrementBigInteger()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementBigInteger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000BB50 File Offset: 0x00009D50
		// Note: this type is marked as 'beforefieldinit'.
		static AutoIncrementBigInteger()
		{
			Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "AutoIncrementBigInteger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr);
			AutoIncrementBigInteger.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, "_current");
			AutoIncrementBigInteger.NativeFieldInfoPtr__seed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, "_seed");
			AutoIncrementBigInteger.NativeFieldInfoPtr__step = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, "_step");
			AutoIncrementBigInteger.NativeMethodInfoPtr_get_Current_Internal_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663538);
			AutoIncrementBigInteger.NativeMethodInfoPtr_set_Current_Internal_Virtual_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663539);
			AutoIncrementBigInteger.NativeMethodInfoPtr_get_DataType_Internal_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663540);
			AutoIncrementBigInteger.NativeMethodInfoPtr_get_Seed_Internal_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663541);
			AutoIncrementBigInteger.NativeMethodInfoPtr_set_Seed_Internal_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663542);
			AutoIncrementBigInteger.NativeMethodInfoPtr_get_Step_Internal_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663543);
			AutoIncrementBigInteger.NativeMethodInfoPtr_set_Step_Internal_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663544);
			AutoIncrementBigInteger.NativeMethodInfoPtr_MoveAfter_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663545);
			AutoIncrementBigInteger.NativeMethodInfoPtr_SetCurrent_Internal_Virtual_Void_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663546);
			AutoIncrementBigInteger.NativeMethodInfoPtr_SetCurrentAndIncrement_Internal_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663547);
			AutoIncrementBigInteger.NativeMethodInfoPtr_BoundaryCheck_Private_Boolean_BigInteger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663548);
			AutoIncrementBigInteger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementBigInteger>.NativeClassPtr, 100663549);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000B640 File Offset: 0x00009840
		public AutoIncrementBigInteger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000BCAC File Offset: 0x00009EAC
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000BCDE File Offset: 0x00009EDE
		public BigInteger _current
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementBigInteger.NativeFieldInfoPtr__current);
				return new BigInteger(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BigInteger>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementBigInteger.NativeFieldInfoPtr__current), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<BigInteger>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000BD14 File Offset: 0x00009F14
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000BD3C File Offset: 0x00009F3C
		public unsafe long _seed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementBigInteger.NativeFieldInfoPtr__seed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementBigInteger.NativeFieldInfoPtr__seed)) = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000BD60 File Offset: 0x00009F60
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x0000BD92 File Offset: 0x00009F92
		public BigInteger _step
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementBigInteger.NativeFieldInfoPtr__step);
				return new BigInteger(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BigInteger>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementBigInteger.NativeFieldInfoPtr__step), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<BigInteger>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeFieldInfoPtr__current;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeFieldInfoPtr__seed;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeFieldInfoPtr__step;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Internal_Virtual_get_Object_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_set_Current_Internal_Virtual_set_Void_Object_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_get_DataType_Internal_Virtual_get_Type_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_get_Seed_Internal_Virtual_get_Int64_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_set_Seed_Internal_Virtual_set_Void_Int64_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_get_Step_Internal_Virtual_get_Int64_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_set_Step_Internal_Virtual_set_Void_Int64_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_MoveAfter_Internal_Virtual_Void_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrent_Internal_Virtual_Void_Object_IFormatProvider_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentAndIncrement_Internal_Virtual_Void_Object_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_BoundaryCheck_Private_Boolean_BigInteger_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
