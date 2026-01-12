using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NJsonSchema.Generation.TypeMappers
{
	// Token: 0x0200007D RID: 125
	public class ITypeMapper : Il2CppObjectBase
	{
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0001C174 File Offset: 0x0001A374
		public unsafe virtual Type MappedType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITypeMapper.NativeMethodInfoPtr_get_MappedType_Public_Abstract_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0001C1D8 File Offset: 0x0001A3D8
		public unsafe virtual bool UseReference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITypeMapper.NativeMethodInfoPtr_get_UseReference_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0001C234 File Offset: 0x0001A434
		[CallerCount(0)]
		public unsafe virtual void GenerateSchema(JsonSchema schema, TypeMapperContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITypeMapper.NativeMethodInfoPtr_GenerateSchema_Public_Abstract_Virtual_New_Void_JsonSchema_TypeMapperContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0001C2B0 File Offset: 0x0001A4B0
		// Note: this type is marked as 'beforefieldinit'.
		static ITypeMapper()
		{
			Il2CppClassPointerStore<ITypeMapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation.TypeMappers", "ITypeMapper");
			ITypeMapper.NativeMethodInfoPtr_get_MappedType_Public_Abstract_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITypeMapper>.NativeClassPtr, 100663784);
			ITypeMapper.NativeMethodInfoPtr_get_UseReference_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITypeMapper>.NativeClassPtr, 100663785);
			ITypeMapper.NativeMethodInfoPtr_GenerateSchema_Public_Abstract_Virtual_New_Void_JsonSchema_TypeMapperContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITypeMapper>.NativeClassPtr, 100663786);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00002EE1 File Offset: 0x000010E1
		public ITypeMapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeMethodInfoPtr_get_MappedType_Public_Abstract_Virtual_New_get_Type_0;

		// Token: 0x040003DE RID: 990
		private static readonly IntPtr NativeMethodInfoPtr_get_UseReference_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeMethodInfoPtr_GenerateSchema_Public_Abstract_Virtual_New_Void_JsonSchema_TypeMapperContext_0;
	}
}
