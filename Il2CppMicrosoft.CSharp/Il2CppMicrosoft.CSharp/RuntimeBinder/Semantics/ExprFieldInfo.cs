using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000A7 RID: 167
	public sealed class ExprFieldInfo : ExprWithType
	{
		// Token: 0x06000814 RID: 2068 RVA: 0x0003055C File Offset: 0x0002E75C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973385, RefRangeEnd = 973386, XrefRangeStart = 973381, XrefRangeEnd = 973385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprFieldInfo(FieldSymbol field, AggregateType fieldType, CType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprFieldInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(field);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fieldType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFieldInfo.NativeMethodInfoPtr__ctor_Public_Void_FieldSymbol_AggregateType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x000305F0 File Offset: 0x0002E7F0
		public unsafe FieldSymbol Field
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFieldInfo.NativeMethodInfoPtr_get_Field_Public_get_FieldSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x00030648 File Offset: 0x0002E848
		public unsafe AggregateType FieldType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFieldInfo.NativeMethodInfoPtr_get_FieldType_Public_get_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
			}
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x000306A0 File Offset: 0x0002E8A0
		// Note: this type is marked as 'beforefieldinit'.
		static ExprFieldInfo()
		{
			Il2CppClassPointerStore<ExprFieldInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprFieldInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprFieldInfo>.NativeClassPtr);
			ExprFieldInfo.NativeFieldInfoPtr_field_Private_FieldSymbol_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprFieldInfo>.NativeClassPtr, "<Field>k__BackingField");
			ExprFieldInfo.NativeFieldInfoPtr_field_Private_AggregateType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprFieldInfo>.NativeClassPtr, "<FieldType>k__BackingField");
			ExprFieldInfo.NativeMethodInfoPtr__ctor_Public_Void_FieldSymbol_AggregateType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFieldInfo>.NativeClassPtr, 100664397);
			ExprFieldInfo.NativeMethodInfoPtr_get_Field_Public_get_FieldSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFieldInfo>.NativeClassPtr, 100664398);
			ExprFieldInfo.NativeMethodInfoPtr_get_FieldType_Public_get_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFieldInfo>.NativeClassPtr, 100664399);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprFieldInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x00030734 File Offset: 0x0002E934
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x00030768 File Offset: 0x0002E968
		public unsafe FieldSymbol field_Private_FieldSymbol_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprFieldInfo.NativeFieldInfoPtr_field_Private_FieldSymbol_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FieldSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprFieldInfo.NativeFieldInfoPtr_field_Private_FieldSymbol_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x00030790 File Offset: 0x0002E990
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x000307C4 File Offset: 0x0002E9C4
		public unsafe AggregateType field_Private_AggregateType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprFieldInfo.NativeFieldInfoPtr_field_Private_AggregateType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprFieldInfo.NativeFieldInfoPtr_field_Private_AggregateType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008EA RID: 2282
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FieldSymbol_0;

		// Token: 0x040008EB RID: 2283
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_AggregateType_0;

		// Token: 0x040008EC RID: 2284
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FieldSymbol_AggregateType_CType_0;

		// Token: 0x040008ED RID: 2285
		private static readonly IntPtr NativeMethodInfoPtr_get_Field_Public_get_FieldSymbol_0;

		// Token: 0x040008EE RID: 2286
		private static readonly IntPtr NativeMethodInfoPtr_get_FieldType_Public_get_AggregateType_0;
	}
}
