using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Linq.Expressions;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000074 RID: 116
	public class NoThrowExpressionVisitor : ExpressionVisitor
	{
		// Token: 0x060005F0 RID: 1520 RVA: 0x00021A58 File Offset: 0x0001FC58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884937, XrefRangeEnd = 884958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitConditional(ConditionalExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoThrowExpressionVisitor.NativeMethodInfoPtr_VisitConditional_Protected_Virtual_Expression_ConditionalExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00021AD0 File Offset: 0x0001FCD0
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoThrowExpressionVisitor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoThrowExpressionVisitor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoThrowExpressionVisitor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00021B1C File Offset: 0x0001FD1C
		// Note: this type is marked as 'beforefieldinit'.
		static NoThrowExpressionVisitor()
		{
			Il2CppClassPointerStore<NoThrowExpressionVisitor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "NoThrowExpressionVisitor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoThrowExpressionVisitor>.NativeClassPtr);
			NoThrowExpressionVisitor.NativeFieldInfoPtr_ErrorResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoThrowExpressionVisitor>.NativeClassPtr, "ErrorResult");
			NoThrowExpressionVisitor.NativeMethodInfoPtr_VisitConditional_Protected_Virtual_Expression_ConditionalExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoThrowExpressionVisitor>.NativeClassPtr, 100664050);
			NoThrowExpressionVisitor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoThrowExpressionVisitor>.NativeClassPtr, 100664051);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00021B88 File Offset: 0x0001FD88
		public NoThrowExpressionVisitor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00021B94 File Offset: 0x0001FD94
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x00021BBF File Offset: 0x0001FDBF
		public unsafe static Object ErrorResult
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NoThrowExpressionVisitor.NativeFieldInfoPtr_ErrorResult, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NoThrowExpressionVisitor.NativeFieldInfoPtr_ErrorResult, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004EA RID: 1258
		private static readonly IntPtr NativeFieldInfoPtr_ErrorResult;

		// Token: 0x040004EB RID: 1259
		private static readonly IntPtr NativeMethodInfoPtr_VisitConditional_Protected_Virtual_Expression_ConditionalExpression_0;

		// Token: 0x040004EC RID: 1260
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
