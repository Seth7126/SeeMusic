using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000C8 RID: 200
	public class BlockExpressionList : Object
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x0002C838 File Offset: 0x0002AA38
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BlockExpressionList(BlockExpression provider, Expression arg0)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr__ctor_Internal_Void_BlockExpression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0002C8B4 File Offset: 0x0002AAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856712, XrefRangeEnd = 856713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int IndexOf(Expression item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_IndexOf_Public_Virtual_Final_New_Int32_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0002C91C File Offset: 0x0002AB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856713, XrefRangeEnd = 856716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Insert(int index, Expression item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(item);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_Insert_Public_Virtual_Final_New_Void_Int32_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0002C988 File Offset: 0x0002AB88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856716, XrefRangeEnd = 856719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RemoveAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_RemoveAt_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000187 RID: 391
		public unsafe virtual Expression this[int index]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_Expression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856719, XrefRangeEnd = 856722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_Int32_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0002CAB0 File Offset: 0x0002ACB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856722, XrefRangeEnd = 856725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Add(Expression item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0002CB0C File Offset: 0x0002AD0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856725, XrefRangeEnd = 856728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0002CB50 File Offset: 0x0002AD50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856728, XrefRangeEnd = 856730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Contains(Expression item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0002CBB8 File Offset: 0x0002ADB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856730, XrefRangeEnd = 856737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyTo(Il2CppReferenceArray<Expression> array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_Expression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0002CC24 File Offset: 0x0002AE24
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0002CC74 File Offset: 0x0002AE74
		public unsafe virtual bool IsReadOnly
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856737, XrefRangeEnd = 856740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0002CCC4 File Offset: 0x0002AEC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856740, XrefRangeEnd = 856743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Remove(Expression item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0002CD2C File Offset: 0x0002AF2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856743, XrefRangeEnd = 856748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<Expression> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Expression>>(intPtr3) : null;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0002CD84 File Offset: 0x0002AF84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0002CDDC File Offset: 0x0002AFDC
		// Note: this type is marked as 'beforefieldinit'.
		static BlockExpressionList()
		{
			Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "BlockExpressionList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr);
			BlockExpressionList.NativeFieldInfoPtr__block = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, "_block");
			BlockExpressionList.NativeFieldInfoPtr__arg0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, "_arg0");
			BlockExpressionList.NativeMethodInfoPtr__ctor_Internal_Void_BlockExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664091);
			BlockExpressionList.NativeMethodInfoPtr_IndexOf_Public_Virtual_Final_New_Int32_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664092);
			BlockExpressionList.NativeMethodInfoPtr_Insert_Public_Virtual_Final_New_Void_Int32_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664093);
			BlockExpressionList.NativeMethodInfoPtr_RemoveAt_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664094);
			BlockExpressionList.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_Expression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664095);
			BlockExpressionList.NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_Int32_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664096);
			BlockExpressionList.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664097);
			BlockExpressionList.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664098);
			BlockExpressionList.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664099);
			BlockExpressionList.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_Expression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664100);
			BlockExpressionList.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664101);
			BlockExpressionList.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664102);
			BlockExpressionList.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664103);
			BlockExpressionList.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664104);
			BlockExpressionList.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, 100664105);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00002075 File Offset: 0x00000275
		public BlockExpressionList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0002CF60 File Offset: 0x0002B160
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x0002CF94 File Offset: 0x0002B194
		public unsafe BlockExpression _block
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList.NativeFieldInfoPtr__block);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList.NativeFieldInfoPtr__block), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0002CFBC File Offset: 0x0002B1BC
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x0002CFF0 File Offset: 0x0002B1F0
		public unsafe Expression _arg0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList.NativeFieldInfoPtr__arg0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList.NativeFieldInfoPtr__arg0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeFieldInfoPtr__block;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeFieldInfoPtr__arg0;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BlockExpression_Expression_0;

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Virtual_Final_New_Int32_Expression_0;

		// Token: 0x04000494 RID: 1172
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Virtual_Final_New_Void_Int32_Expression_0;

		// Token: 0x04000495 RID: 1173
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAt_Public_Virtual_Final_New_Void_Int32_0;

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_Expression_Int32_0;

		// Token: 0x04000497 RID: 1175
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_Int32_Expression_0;

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_Expression_0;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_Expression_0;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_Expression_Int32_0;

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400049D RID: 1181
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400049E RID: 1182
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_Expression_0;

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_Expression_0;

		// Token: 0x040004A0 RID: 1184
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x020000C9 RID: 201
		[ObfuscatedName("System.Linq.Expressions.BlockExpressionList/<GetEnumerator>d__18")]
		public sealed class _GetEnumerator_d__18 : Object
		{
			// Token: 0x060006AE RID: 1710 RVA: 0x0002D018 File Offset: 0x0002B218
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetEnumerator_d__18(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006AF RID: 1711 RVA: 0x0002D078 File Offset: 0x0002B278
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006B0 RID: 1712 RVA: 0x0002D0BC File Offset: 0x0002B2BC
			[CallerCount(0)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700018E RID: 398
			// (get) Token: 0x060006B1 RID: 1713 RVA: 0x0002D10C File Offset: 0x0002B30C
			public unsafe Expression System.Collections.Generic.IEnumerator<System.Linq.Expressions.Expression>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Linq_Expressions_Expression__get_Current_Private_Virtual_Final_New_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x060006B2 RID: 1714 RVA: 0x0002D164 File Offset: 0x0002B364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856706, XrefRangeEnd = 856712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700018F RID: 399
			// (get) Token: 0x060006B3 RID: 1715 RVA: 0x0002D1A8 File Offset: 0x0002B3A8
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060006B4 RID: 1716 RVA: 0x0002D200 File Offset: 0x0002B400
			// Note: this type is marked as 'beforefieldinit'.
			static _GetEnumerator_d__18()
			{
				Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BlockExpressionList>.NativeClassPtr, "<GetEnumerator>d__18");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr);
				BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr, "<>1__state");
				BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr_field_Private_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr, "<>2__current");
				BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr_field_Public_BlockExpressionList_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr, "<>4__this");
				BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr, "<i>5__2");
				BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr, 100664106);
				BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr, 100664107);
				BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr, 100664108);
				BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Linq_Expressions_Expression__get_Current_Private_Virtual_Final_New_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr, 100664109);
				BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr, 100664110);
				BlockExpressionList._GetEnumerator_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlockExpressionList._GetEnumerator_d__18>.NativeClassPtr, 100664111);
			}

			// Token: 0x060006B5 RID: 1717 RVA: 0x00002075 File Offset: 0x00000275
			public _GetEnumerator_d__18(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0002D2F4 File Offset: 0x0002B4F4
			// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0002D31C File Offset: 0x0002B51C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0002D340 File Offset: 0x0002B540
			// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0002D374 File Offset: 0x0002B574
			public unsafe Expression field_Private_Expression_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr_field_Private_Expression_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr_field_Private_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018C RID: 396
			// (get) Token: 0x060006BA RID: 1722 RVA: 0x0002D39C File Offset: 0x0002B59C
			// (set) Token: 0x060006BB RID: 1723 RVA: 0x0002D3D0 File Offset: 0x0002B5D0
			public unsafe BlockExpressionList field_Public_BlockExpressionList_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr_field_Public_BlockExpressionList_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BlockExpressionList>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr_field_Public_BlockExpressionList_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018D RID: 397
			// (get) Token: 0x060006BC RID: 1724 RVA: 0x0002D3F8 File Offset: 0x0002B5F8
			// (set) Token: 0x060006BD RID: 1725 RVA: 0x0002D420 File Offset: 0x0002B620
			public unsafe int _i_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr__i_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BlockExpressionList._GetEnumerator_d__18.NativeFieldInfoPtr__i_5__2)) = value;
				}
			}

			// Token: 0x040004A1 RID: 1185
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040004A2 RID: 1186
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_0;

			// Token: 0x040004A3 RID: 1187
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BlockExpressionList_0;

			// Token: 0x040004A4 RID: 1188
			private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

			// Token: 0x040004A5 RID: 1189
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040004A6 RID: 1190
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004A7 RID: 1191
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040004A8 RID: 1192
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Linq_Expressions_Expression__get_Current_Private_Virtual_Final_New_get_Expression_0;

			// Token: 0x040004A9 RID: 1193
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004AA RID: 1194
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
