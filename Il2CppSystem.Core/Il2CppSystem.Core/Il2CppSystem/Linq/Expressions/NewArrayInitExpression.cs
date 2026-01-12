using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000121 RID: 289
	public sealed class NewArrayInitExpression : NewArrayExpression
	{
		// Token: 0x06000A76 RID: 2678 RVA: 0x00043890 File Offset: 0x00041A90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 859950, XrefRangeEnd = 859951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NewArrayInitExpression(Type type, ReadOnlyCollection<Expression> expressions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NewArrayInitExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewArrayInitExpression.NativeMethodInfoPtr__ctor_Internal_Void_Type_ReadOnlyCollection_1_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x0004390C File Offset: 0x00041B0C
		public unsafe override ExpressionType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewArrayInitExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x0004395C File Offset: 0x00041B5C
		// Note: this type is marked as 'beforefieldinit'.
		static NewArrayInitExpression()
		{
			Il2CppClassPointerStore<NewArrayInitExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "NewArrayInitExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NewArrayInitExpression>.NativeClassPtr);
			NewArrayInitExpression.NativeMethodInfoPtr__ctor_Internal_Void_Type_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewArrayInitExpression>.NativeClassPtr, 100664675);
			NewArrayInitExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewArrayInitExpression>.NativeClassPtr, 100664676);
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x000439B4 File Offset: 0x00041BB4
		public NewArrayInitExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007BD RID: 1981
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_ReadOnlyCollection_1_Expression_0;

		// Token: 0x040007BE RID: 1982
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0;
	}
}
