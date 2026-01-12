using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000125 RID: 293
	public sealed class ByRefParameterExpression : TypedParameterExpression
	{
		// Token: 0x06000A9C RID: 2716 RVA: 0x00044564 File Offset: 0x00042764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860069, XrefRangeEnd = 860070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByRefParameterExpression(Type type, string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ByRefParameterExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByRefParameterExpression.NativeMethodInfoPtr__ctor_Internal_Void_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x000445E0 File Offset: 0x000427E0
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool GetIsByRef()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByRefParameterExpression.NativeMethodInfoPtr_GetIsByRef_Internal_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00044630 File Offset: 0x00042830
		// Note: this type is marked as 'beforefieldinit'.
		static ByRefParameterExpression()
		{
			Il2CppClassPointerStore<ByRefParameterExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "ByRefParameterExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ByRefParameterExpression>.NativeClassPtr);
			ByRefParameterExpression.NativeMethodInfoPtr__ctor_Internal_Void_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByRefParameterExpression>.NativeClassPtr, 100664697);
			ByRefParameterExpression.NativeMethodInfoPtr_GetIsByRef_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByRefParameterExpression>.NativeClassPtr, 100664698);
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00044688 File Offset: 0x00042888
		public ByRefParameterExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_String_0;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeMethodInfoPtr_GetIsByRef_Internal_Virtual_Boolean_0;
	}
}
