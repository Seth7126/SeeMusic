using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000127 RID: 295
	public sealed class PrimitiveParameterExpression<T> : ParameterExpression
	{
		// Token: 0x06000AA6 RID: 2726 RVA: 0x0004483C File Offset: 0x00042A3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 860122, RefRangeEnd = 860123, XrefRangeStart = 860077, XrefRangeEnd = 860122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrimitiveParameterExpression(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrimitiveParameterExpression<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrimitiveParameterExpression<T>.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x000448A0 File Offset: 0x00042AA0
		public unsafe override Type Type
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860123, XrefRangeEnd = 860139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrimitiveParameterExpression<T>.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x000448F8 File Offset: 0x00042AF8
		// Note: this type is marked as 'beforefieldinit'.
		static PrimitiveParameterExpression()
		{
			Il2CppClassPointerStore<PrimitiveParameterExpression<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "PrimitiveParameterExpression`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrimitiveParameterExpression<T>>.NativeClassPtr);
			PrimitiveParameterExpression<T>.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrimitiveParameterExpression<T>>.NativeClassPtr, 100664701);
			PrimitiveParameterExpression<T>.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrimitiveParameterExpression<T>>.NativeClassPtr, 100664702);
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x000447D4 File Offset: 0x000429D4
		public PrimitiveParameterExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007DC RID: 2012
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x040007DD RID: 2013
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;
	}
}
