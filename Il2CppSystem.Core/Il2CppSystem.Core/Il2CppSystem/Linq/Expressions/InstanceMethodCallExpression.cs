using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000113 RID: 275
	public class InstanceMethodCallExpression : MethodCallExpression
	{
		// Token: 0x060009E2 RID: 2530 RVA: 0x00040738 File Offset: 0x0003E938
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 859645, RefRangeEnd = 859654, XrefRangeStart = 859639, XrefRangeEnd = 859645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstanceMethodCallExpression(MethodInfo method, Expression instance)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstanceMethodCallExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceMethodCallExpression.NativeMethodInfoPtr__ctor_Public_Void_MethodInfo_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x000407B4 File Offset: 0x0003E9B4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression GetInstance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InstanceMethodCallExpression.NativeMethodInfoPtr_GetInstance_Internal_Virtual_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00040818 File Offset: 0x0003EA18
		// Note: this type is marked as 'beforefieldinit'.
		static InstanceMethodCallExpression()
		{
			Il2CppClassPointerStore<InstanceMethodCallExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "InstanceMethodCallExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstanceMethodCallExpression>.NativeClassPtr);
			InstanceMethodCallExpression.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstanceMethodCallExpression>.NativeClassPtr, "_instance");
			InstanceMethodCallExpression.NativeMethodInfoPtr__ctor_Public_Void_MethodInfo_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceMethodCallExpression>.NativeClassPtr, 100664607);
			InstanceMethodCallExpression.NativeMethodInfoPtr_GetInstance_Internal_Virtual_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceMethodCallExpression>.NativeClassPtr, 100664608);
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00040884 File Offset: 0x0003EA84
		public InstanceMethodCallExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x00040890 File Offset: 0x0003EA90
		// (set) Token: 0x060009E7 RID: 2535 RVA: 0x000408C4 File Offset: 0x0003EAC4
		public unsafe Expression _instance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstanceMethodCallExpression.NativeFieldInfoPtr__instance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstanceMethodCallExpression.NativeFieldInfoPtr__instance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400075F RID: 1887
		private static readonly IntPtr NativeFieldInfoPtr__instance;

		// Token: 0x04000760 RID: 1888
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethodInfo_Expression_0;

		// Token: 0x04000761 RID: 1889
		private static readonly IntPtr NativeMethodInfoPtr_GetInstance_Internal_Virtual_Expression_0;
	}
}
