using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Numerics;

namespace Il2CppSystem.Data
{
	// Token: 0x0200001B RID: 27
	public sealed class AutoIncrementInt64 : AutoIncrementValue
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000B0C4 File Offset: 0x000092C4
		// (set) Token: 0x0600017A RID: 378 RVA: 0x0000B11C File Offset: 0x0000931C
		public unsafe override Object Current
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679485, XrefRangeEnd = 679488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_get_Current_Internal_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679488, XrefRangeEnd = 679491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_set_Current_Internal_Virtual_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600017B RID: 379 RVA: 0x0000B178 File Offset: 0x00009378
		public unsafe override Type DataType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679491, XrefRangeEnd = 679497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_get_DataType_Internal_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000B1D0 File Offset: 0x000093D0
		// (set) Token: 0x0600017D RID: 381 RVA: 0x0000B220 File Offset: 0x00009420
		public unsafe override long Seed
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_get_Seed_Internal_Virtual_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679497, XrefRangeEnd = 679502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_set_Seed_Internal_Virtual_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000B274 File Offset: 0x00009474
		// (set) Token: 0x0600017F RID: 383 RVA: 0x0000B2C4 File Offset: 0x000094C4
		public unsafe override long Step
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_get_Step_Internal_Virtual_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_set_Step_Internal_Virtual_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000B318 File Offset: 0x00009518
		[CallerCount(0)]
		public unsafe override void MoveAfter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_MoveAfter_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000B35C File Offset: 0x0000955C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679502, XrefRangeEnd = 679506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_SetCurrent_Internal_Virtual_Void_Object_IFormatProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000B3D0 File Offset: 0x000095D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679506, XrefRangeEnd = 679525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetCurrentAndIncrement(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_SetCurrentAndIncrement_Internal_Virtual_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000B42C File Offset: 0x0000962C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679529, RefRangeEnd = 679531, XrefRangeStart = 679525, XrefRangeEnd = 679529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool BoundaryCheck(BigInteger value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr_BoundaryCheck_Private_Boolean_BigInteger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000B498 File Offset: 0x00009698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679531, XrefRangeEnd = 679532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AutoIncrementInt64()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AutoIncrementInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000B4E4 File Offset: 0x000096E4
		// Note: this type is marked as 'beforefieldinit'.
		static AutoIncrementInt64()
		{
			Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "AutoIncrementInt64");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr);
			AutoIncrementInt64.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, "_current");
			AutoIncrementInt64.NativeFieldInfoPtr__seed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, "_seed");
			AutoIncrementInt64.NativeFieldInfoPtr__step = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, "_step");
			AutoIncrementInt64.NativeMethodInfoPtr_get_Current_Internal_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663526);
			AutoIncrementInt64.NativeMethodInfoPtr_set_Current_Internal_Virtual_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663527);
			AutoIncrementInt64.NativeMethodInfoPtr_get_DataType_Internal_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663528);
			AutoIncrementInt64.NativeMethodInfoPtr_get_Seed_Internal_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663529);
			AutoIncrementInt64.NativeMethodInfoPtr_set_Seed_Internal_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663530);
			AutoIncrementInt64.NativeMethodInfoPtr_get_Step_Internal_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663531);
			AutoIncrementInt64.NativeMethodInfoPtr_set_Step_Internal_Virtual_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663532);
			AutoIncrementInt64.NativeMethodInfoPtr_MoveAfter_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663533);
			AutoIncrementInt64.NativeMethodInfoPtr_SetCurrent_Internal_Virtual_Void_Object_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663534);
			AutoIncrementInt64.NativeMethodInfoPtr_SetCurrentAndIncrement_Internal_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663535);
			AutoIncrementInt64.NativeMethodInfoPtr_BoundaryCheck_Private_Boolean_BigInteger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663536);
			AutoIncrementInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoIncrementInt64>.NativeClassPtr, 100663537);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000B640 File Offset: 0x00009840
		public AutoIncrementInt64(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000B64C File Offset: 0x0000984C
		// (set) Token: 0x06000188 RID: 392 RVA: 0x0000B674 File Offset: 0x00009874
		public unsafe long _current
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementInt64.NativeFieldInfoPtr__current);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementInt64.NativeFieldInfoPtr__current)) = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000189 RID: 393 RVA: 0x0000B698 File Offset: 0x00009898
		// (set) Token: 0x0600018A RID: 394 RVA: 0x0000B6C0 File Offset: 0x000098C0
		public unsafe long _seed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementInt64.NativeFieldInfoPtr__seed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementInt64.NativeFieldInfoPtr__seed)) = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000B6E4 File Offset: 0x000098E4
		// (set) Token: 0x0600018C RID: 396 RVA: 0x0000B70C File Offset: 0x0000990C
		public unsafe long _step
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementInt64.NativeFieldInfoPtr__step);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AutoIncrementInt64.NativeFieldInfoPtr__step)) = value;
			}
		}

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeFieldInfoPtr__current;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeFieldInfoPtr__seed;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeFieldInfoPtr__step;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Internal_Virtual_get_Object_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_set_Current_Internal_Virtual_set_Void_Object_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_get_DataType_Internal_Virtual_get_Type_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_get_Seed_Internal_Virtual_get_Int64_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_set_Seed_Internal_Virtual_set_Void_Int64_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_get_Step_Internal_Virtual_get_Int64_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_set_Step_Internal_Virtual_set_Void_Int64_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_MoveAfter_Internal_Virtual_Void_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrent_Internal_Virtual_Void_Object_IFormatProvider_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentAndIncrement_Internal_Virtual_Void_Object_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr_BoundaryCheck_Private_Boolean_BigInteger_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
