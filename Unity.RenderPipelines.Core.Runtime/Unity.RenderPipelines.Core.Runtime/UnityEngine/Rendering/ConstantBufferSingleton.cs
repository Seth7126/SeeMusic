using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200008E RID: 142
	public class ConstantBufferSingleton<CBType> : ConstantBuffer<CBType> where CBType : new()
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00023B4C File Offset: 0x00021D4C
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x00023B94 File Offset: 0x00021D94
		public unsafe static ConstantBufferSingleton<CBType> instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928374, XrefRangeEnd = 928394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBufferSingleton<CBType>.NativeMethodInfoPtr_get_instance_Internal_Static_get_ConstantBufferSingleton_1_CBType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstantBufferSingleton<CBType>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928394, XrefRangeEnd = 928399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBufferSingleton<CBType>.NativeMethodInfoPtr_set_instance_Internal_Static_set_Void_ConstantBufferSingleton_1_CBType_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00023BE0 File Offset: 0x00021DE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928399, XrefRangeEnd = 928403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConstantBufferSingleton<CBType>.NativeMethodInfoPtr_Release_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00023C30 File Offset: 0x00021E30
		[CallerCount(0)]
		public unsafe ConstantBufferSingleton()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstantBufferSingleton<CBType>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBufferSingleton<CBType>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00023C7C File Offset: 0x00021E7C
		// Note: this type is marked as 'beforefieldinit'.
		static ConstantBufferSingleton()
		{
			Il2CppClassPointerStore<ConstantBufferSingleton<CBType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ConstantBufferSingleton`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConstantBufferSingleton<CBType>>.NativeClassPtr);
			ConstantBufferSingleton<CBType>.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstantBufferSingleton<CBType>>.NativeClassPtr, "s_Instance");
			ConstantBufferSingleton<CBType>.NativeMethodInfoPtr_get_instance_Internal_Static_get_ConstantBufferSingleton_1_CBType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBufferSingleton<CBType>>.NativeClassPtr, 100664012);
			ConstantBufferSingleton<CBType>.NativeMethodInfoPtr_set_instance_Internal_Static_set_Void_ConstantBufferSingleton_1_CBType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBufferSingleton<CBType>>.NativeClassPtr, 100664013);
			ConstantBufferSingleton<CBType>.NativeMethodInfoPtr_Release_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBufferSingleton<CBType>>.NativeClassPtr, 100664014);
			ConstantBufferSingleton<CBType>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBufferSingleton<CBType>>.NativeClassPtr, 100664015);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00023D4B File Offset: 0x00021F4B
		public ConstantBufferSingleton(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00023D54 File Offset: 0x00021F54
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x00023D7F File Offset: 0x00021F7F
		public unsafe static ConstantBufferSingleton<CBType> s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConstantBufferSingleton<CBType>.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstantBufferSingleton<CBType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConstantBufferSingleton<CBType>.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400055D RID: 1373
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x0400055E RID: 1374
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Internal_Static_get_ConstantBufferSingleton_1_CBType_0;

		// Token: 0x0400055F RID: 1375
		private static readonly IntPtr NativeMethodInfoPtr_set_instance_Internal_Static_set_Void_ConstantBufferSingleton_1_CBType_0;

		// Token: 0x04000560 RID: 1376
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Virtual_Void_0;

		// Token: 0x04000561 RID: 1377
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
