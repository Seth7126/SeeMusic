using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering
{
	// Token: 0x0200007E RID: 126
	public class ConstantBuffer : Object
	{
		// Token: 0x0600075D RID: 1885 RVA: 0x00022578 File Offset: 0x00020778
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928160, RefRangeEnd = 928161, XrefRangeStart = 928159, XrefRangeEnd = 928160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushGlobal<CBType>(CommandBuffer cmd, [In] ref CBType data, int shaderId) where CBType : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderId;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_PushGlobal_Public_Static_Void_CommandBuffer_byref_CBType_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<CBType>(intPtr4, false, false));
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00022610 File Offset: 0x00020810
		[CallerCount(0)]
		public unsafe static void PushGlobal<CBType>([In] ref CBType data, int shaderId) where CBType : new()
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(data);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderId;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_PushGlobal_Public_Static_Void_byref_CBType_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<CBType>(intPtr4, false, false));
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00022690 File Offset: 0x00020890
		[CallerCount(0)]
		public unsafe static void Push<CBType>(CommandBuffer cmd, [In] ref CBType data, ComputeShader cs, int shaderId) where CBType : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cs);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderId;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_Push_Public_Static_Void_CommandBuffer_byref_CBType_ComputeShader_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<CBType>(intPtr4, false, false));
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00022740 File Offset: 0x00020940
		[CallerCount(0)]
		public unsafe static void Push<CBType>([In] ref CBType data, ComputeShader cs, int shaderId) where CBType : new()
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(data);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderId;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_Push_Public_Static_Void_byref_CBType_ComputeShader_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<CBType>(intPtr4, false, false));
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x000227D8 File Offset: 0x000209D8
		[CallerCount(0)]
		public unsafe static void Push<CBType>(CommandBuffer cmd, [In] ref CBType data, Material mat, int shaderId) where CBType : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderId;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_Push_Public_Static_Void_CommandBuffer_byref_CBType_Material_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<CBType>(intPtr4, false, false));
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00022888 File Offset: 0x00020A88
		[CallerCount(0)]
		public unsafe static void Push<CBType>([In] ref CBType data, Material mat, int shaderId) where CBType : new()
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(data);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderId;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_Push_Public_Static_Void_byref_CBType_Material_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<CBType>(intPtr4, false, false));
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00022920 File Offset: 0x00020B20
		[CallerCount(0)]
		public unsafe static void UpdateData<CBType>(CommandBuffer cmd, [In] ref CBType data) where CBType : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_UpdateData_Public_Static_Void_CommandBuffer_byref_CBType_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<CBType>(intPtr4, false, false));
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x000229A4 File Offset: 0x00020BA4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 928162, RefRangeEnd = 928166, XrefRangeStart = 928161, XrefRangeEnd = 928162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateData<CBType>([In] ref CBType data) where CBType : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(data);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_UpdateData_Public_Static_Void_byref_CBType_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				data = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<CBType>(intPtr4, false, false));
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00022A10 File Offset: 0x00020C10
		[CallerCount(0)]
		public unsafe static void SetGlobal<CBType>(CommandBuffer cmd, int shaderId) where CBType : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_SetGlobal_Public_Static_Void_CommandBuffer_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00022A70 File Offset: 0x00020C70
		[CallerCount(0)]
		public unsafe static void SetGlobal<CBType>(int shaderId) where CBType : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref shaderId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_SetGlobal_Public_Static_Void_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00022AB8 File Offset: 0x00020CB8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 928166, RefRangeEnd = 928170, XrefRangeStart = 928166, XrefRangeEnd = 928166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Set<CBType>(CommandBuffer cmd, ComputeShader cs, int shaderId) where CBType : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_Set_Public_Static_Void_CommandBuffer_ComputeShader_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00022B30 File Offset: 0x00020D30
		[CallerCount(0)]
		public unsafe static void Set<CBType>(ComputeShader cs, int shaderId) where CBType : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_Set_Public_Static_Void_ComputeShader_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00022B90 File Offset: 0x00020D90
		[CallerCount(0)]
		public unsafe static void Set<CBType>(Material mat, int shaderId) where CBType : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.MethodInfoStoreGeneric_Set_Public_Static_Void_Material_Int32_0<CBType>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00022BF0 File Offset: 0x00020DF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928170, XrefRangeEnd = 928193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseAll()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.NativeMethodInfoPtr_ReleaseAll_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00022C24 File Offset: 0x00020E24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928201, RefRangeEnd = 928202, XrefRangeStart = 928193, XrefRangeEnd = 928201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Register(ConstantBufferBase cb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.NativeMethodInfoPtr_Register_Internal_Static_Void_ConstantBufferBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00022C70 File Offset: 0x00020E70
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstantBuffer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBuffer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00022CBC File Offset: 0x00020EBC
		// Note: this type is marked as 'beforefieldinit'.
		static ConstantBuffer()
		{
			Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ConstantBuffer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr);
			ConstantBuffer.NativeFieldInfoPtr_m_RegisteredConstantBuffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, "m_RegisteredConstantBuffers");
			ConstantBuffer.NativeMethodInfoPtr_PushGlobal_Public_Static_Void_CommandBuffer_byref_CBType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663982);
			ConstantBuffer.NativeMethodInfoPtr_PushGlobal_Public_Static_Void_byref_CBType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663983);
			ConstantBuffer.NativeMethodInfoPtr_Push_Public_Static_Void_CommandBuffer_byref_CBType_ComputeShader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663984);
			ConstantBuffer.NativeMethodInfoPtr_Push_Public_Static_Void_byref_CBType_ComputeShader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663985);
			ConstantBuffer.NativeMethodInfoPtr_Push_Public_Static_Void_CommandBuffer_byref_CBType_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663986);
			ConstantBuffer.NativeMethodInfoPtr_Push_Public_Static_Void_byref_CBType_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663987);
			ConstantBuffer.NativeMethodInfoPtr_UpdateData_Public_Static_Void_CommandBuffer_byref_CBType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663988);
			ConstantBuffer.NativeMethodInfoPtr_UpdateData_Public_Static_Void_byref_CBType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663989);
			ConstantBuffer.NativeMethodInfoPtr_SetGlobal_Public_Static_Void_CommandBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663990);
			ConstantBuffer.NativeMethodInfoPtr_SetGlobal_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663991);
			ConstantBuffer.NativeMethodInfoPtr_Set_Public_Static_Void_CommandBuffer_ComputeShader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663992);
			ConstantBuffer.NativeMethodInfoPtr_Set_Public_Static_Void_ComputeShader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663993);
			ConstantBuffer.NativeMethodInfoPtr_Set_Public_Static_Void_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663994);
			ConstantBuffer.NativeMethodInfoPtr_ReleaseAll_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663995);
			ConstantBuffer.NativeMethodInfoPtr_Register_Internal_Static_Void_ConstantBufferBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663996);
			ConstantBuffer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr, 100663997);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ConstantBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00022E40 File Offset: 0x00021040
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x00022E6B File Offset: 0x0002106B
		public unsafe static List<ConstantBufferBase> m_RegisteredConstantBuffers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConstantBuffer.NativeFieldInfoPtr_m_RegisteredConstantBuffers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ConstantBufferBase>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConstantBuffer.NativeFieldInfoPtr_m_RegisteredConstantBuffers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeFieldInfoPtr_m_RegisteredConstantBuffers;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeMethodInfoPtr_PushGlobal_Public_Static_Void_CommandBuffer_byref_CBType_Int32_0;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeMethodInfoPtr_PushGlobal_Public_Static_Void_byref_CBType_Int32_0;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Static_Void_CommandBuffer_byref_CBType_ComputeShader_Int32_0;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Static_Void_byref_CBType_ComputeShader_Int32_0;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Static_Void_CommandBuffer_byref_CBType_Material_Int32_0;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Static_Void_byref_CBType_Material_Int32_0;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr_UpdateData_Public_Static_Void_CommandBuffer_byref_CBType_0;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_UpdateData_Public_Static_Void_byref_CBType_0;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobal_Public_Static_Void_CommandBuffer_Int32_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobal_Public_Static_Void_Int32_0;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Static_Void_CommandBuffer_ComputeShader_Int32_0;

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Static_Void_ComputeShader_Int32_0;

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Static_Void_Material_Int32_0;

		// Token: 0x0400053D RID: 1341
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseAll_Public_Static_Void_0;

		// Token: 0x0400053E RID: 1342
		private static readonly IntPtr NativeMethodInfoPtr_Register_Internal_Static_Void_ConstantBufferBase_0;

		// Token: 0x0400053F RID: 1343
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200007F RID: 127
		private sealed class MethodInfoStoreGeneric_PushGlobal_Public_Static_Void_CommandBuffer_byref_CBType_Int32_0<CBType>
		{
			// Token: 0x04000540 RID: 1344
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_PushGlobal_Public_Static_Void_CommandBuffer_byref_CBType_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000080 RID: 128
		private sealed class MethodInfoStoreGeneric_PushGlobal_Public_Static_Void_byref_CBType_Int32_0<CBType>
		{
			// Token: 0x04000541 RID: 1345
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_PushGlobal_Public_Static_Void_byref_CBType_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000081 RID: 129
		private sealed class MethodInfoStoreGeneric_Push_Public_Static_Void_CommandBuffer_byref_CBType_ComputeShader_Int32_0<CBType>
		{
			// Token: 0x04000542 RID: 1346
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_Push_Public_Static_Void_CommandBuffer_byref_CBType_ComputeShader_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000082 RID: 130
		private sealed class MethodInfoStoreGeneric_Push_Public_Static_Void_byref_CBType_ComputeShader_Int32_0<CBType>
		{
			// Token: 0x04000543 RID: 1347
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_Push_Public_Static_Void_byref_CBType_ComputeShader_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000083 RID: 131
		private sealed class MethodInfoStoreGeneric_Push_Public_Static_Void_CommandBuffer_byref_CBType_Material_Int32_0<CBType>
		{
			// Token: 0x04000544 RID: 1348
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_Push_Public_Static_Void_CommandBuffer_byref_CBType_Material_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000084 RID: 132
		private sealed class MethodInfoStoreGeneric_Push_Public_Static_Void_byref_CBType_Material_Int32_0<CBType>
		{
			// Token: 0x04000545 RID: 1349
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_Push_Public_Static_Void_byref_CBType_Material_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000085 RID: 133
		private sealed class MethodInfoStoreGeneric_UpdateData_Public_Static_Void_CommandBuffer_byref_CBType_0<CBType>
		{
			// Token: 0x04000546 RID: 1350
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_UpdateData_Public_Static_Void_CommandBuffer_byref_CBType_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000086 RID: 134
		private sealed class MethodInfoStoreGeneric_UpdateData_Public_Static_Void_byref_CBType_0<CBType>
		{
			// Token: 0x04000547 RID: 1351
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_UpdateData_Public_Static_Void_byref_CBType_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000087 RID: 135
		private sealed class MethodInfoStoreGeneric_SetGlobal_Public_Static_Void_CommandBuffer_Int32_0<CBType>
		{
			// Token: 0x04000548 RID: 1352
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_SetGlobal_Public_Static_Void_CommandBuffer_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000088 RID: 136
		private sealed class MethodInfoStoreGeneric_SetGlobal_Public_Static_Void_Int32_0<CBType>
		{
			// Token: 0x04000549 RID: 1353
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_SetGlobal_Public_Static_Void_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000089 RID: 137
		private sealed class MethodInfoStoreGeneric_Set_Public_Static_Void_CommandBuffer_ComputeShader_Int32_0<CBType>
		{
			// Token: 0x0400054A RID: 1354
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_Set_Public_Static_Void_CommandBuffer_ComputeShader_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008A RID: 138
		private sealed class MethodInfoStoreGeneric_Set_Public_Static_Void_ComputeShader_Int32_0<CBType>
		{
			// Token: 0x0400054B RID: 1355
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_Set_Public_Static_Void_ComputeShader_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008B RID: 139
		private sealed class MethodInfoStoreGeneric_Set_Public_Static_Void_Material_Int32_0<CBType>
		{
			// Token: 0x0400054C RID: 1356
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConstantBuffer.NativeMethodInfoPtr_Set_Public_Static_Void_Material_Int32_0, Il2CppClassPointerStore<ConstantBuffer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<CBType>.NativeClassPtr)) }))));
		}
	}
}
