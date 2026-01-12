using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000D3 RID: 211
	public class TypedConstantExpression : ConstantExpression
	{
		// Token: 0x060006FC RID: 1788 RVA: 0x0002E88C File Offset: 0x0002CA8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856867, RefRangeEnd = 856868, XrefRangeStart = 856861, XrefRangeEnd = 856867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypedConstantExpression(Object value, Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypedConstantExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedConstantExpression.NativeMethodInfoPtr__ctor_Internal_Void_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x0002E908 File Offset: 0x0002CB08
		public unsafe override Type Type
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedConstantExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0002E960 File Offset: 0x0002CB60
		// Note: this type is marked as 'beforefieldinit'.
		static TypedConstantExpression()
		{
			Il2CppClassPointerStore<TypedConstantExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "TypedConstantExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypedConstantExpression>.NativeClassPtr);
			TypedConstantExpression.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedConstantExpression>.NativeClassPtr, "<Type>k__BackingField");
			TypedConstantExpression.NativeMethodInfoPtr__ctor_Internal_Void_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedConstantExpression>.NativeClassPtr, 100664141);
			TypedConstantExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedConstantExpression>.NativeClassPtr, 100664142);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0002E9CC File Offset: 0x0002CBCC
		public TypedConstantExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x0002E9D8 File Offset: 0x0002CBD8
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x0002EA0C File Offset: 0x0002CC0C
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedConstantExpression.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedConstantExpression.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_Type_0;

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;
	}
}
