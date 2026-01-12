using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000122 RID: 290
	public sealed class NewArrayBoundsExpression : NewArrayExpression
	{
		// Token: 0x06000A7A RID: 2682 RVA: 0x000439C0 File Offset: 0x00041BC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NewArrayBoundsExpression(Type type, ReadOnlyCollection<Expression> expressions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NewArrayBoundsExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewArrayBoundsExpression.NativeMethodInfoPtr__ctor_Internal_Void_Type_ReadOnlyCollection_1_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00043A3C File Offset: 0x00041C3C
		public unsafe override ExpressionType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewArrayBoundsExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00043A8C File Offset: 0x00041C8C
		// Note: this type is marked as 'beforefieldinit'.
		static NewArrayBoundsExpression()
		{
			Il2CppClassPointerStore<NewArrayBoundsExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "NewArrayBoundsExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NewArrayBoundsExpression>.NativeClassPtr);
			NewArrayBoundsExpression.NativeMethodInfoPtr__ctor_Internal_Void_Type_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewArrayBoundsExpression>.NativeClassPtr, 100664677);
			NewArrayBoundsExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewArrayBoundsExpression>.NativeClassPtr, 100664678);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x000439B4 File Offset: 0x00041BB4
		public NewArrayBoundsExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007BF RID: 1983
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_ReadOnlyCollection_1_Expression_0;

		// Token: 0x040007C0 RID: 1984
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0;
	}
}
