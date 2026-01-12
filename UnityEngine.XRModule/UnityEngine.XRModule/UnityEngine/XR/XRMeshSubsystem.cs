using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Collections;

namespace UnityEngine.XR
{
	// Token: 0x02000071 RID: 113
	public class XRMeshSubsystem : IntegratedSubsystem<XRMeshSubsystemDescriptor>
	{
		// Token: 0x06000227 RID: 551 RVA: 0x000074D0 File Offset: 0x000056D0
		[CallerCount(0)]
		public unsafe void InvokeMeshReadyDelegate(MeshGenerationResult result, Action<MeshGenerationResult> onMeshGenerationComplete)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(result));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onMeshGenerationComplete);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRMeshSubsystem.NativeMethodInfoPtr_InvokeMeshReadyDelegate_Private_Void_MeshGenerationResult_Action_1_MeshGenerationResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00007548 File Offset: 0x00005748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172306, XrefRangeEnd = 1172309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRMeshSubsystem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRMeshSubsystem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRMeshSubsystem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00007594 File Offset: 0x00005794
		// Note: this type is marked as 'beforefieldinit'.
		static XRMeshSubsystem()
		{
			Il2CppClassPointerStore<XRMeshSubsystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "XRMeshSubsystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRMeshSubsystem>.NativeClassPtr);
			XRMeshSubsystem.NativeMethodInfoPtr_InvokeMeshReadyDelegate_Private_Void_MeshGenerationResult_Action_1_MeshGenerationResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRMeshSubsystem>.NativeClassPtr, 100663393);
			XRMeshSubsystem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRMeshSubsystem>.NativeClassPtr, 100663394);
			XRMeshSubsystem.GetMeshInfosAsListDelegateField = IL2CPP.ResolveICall<XRMeshSubsystem.GetMeshInfosAsListDelegate>("UnityEngine.XR.XRMeshSubsystem::GetMeshInfosAsList");
			XRMeshSubsystem.GetMeshInfosAsFixedArrayDelegateField = IL2CPP.ResolveICall<XRMeshSubsystem.GetMeshInfosAsFixedArrayDelegate>("UnityEngine.XR.XRMeshSubsystem::GetMeshInfosAsFixedArray");
			XRMeshSubsystem.get_meshDensityDelegateField = IL2CPP.ResolveICall<XRMeshSubsystem.get_meshDensityDelegate>("UnityEngine.XR.XRMeshSubsystem::get_meshDensity");
			XRMeshSubsystem.set_meshDensityDelegateField = IL2CPP.ResolveICall<XRMeshSubsystem.set_meshDensityDelegate>("UnityEngine.XR.XRMeshSubsystem::set_meshDensity");
			XRMeshSubsystem.GetUpdatedMeshTransformsDelegateField = IL2CPP.ResolveICall<XRMeshSubsystem.GetUpdatedMeshTransformsDelegate>("UnityEngine.XR.XRMeshSubsystem::GetUpdatedMeshTransforms");
			XRMeshSubsystem.GenerateMeshAsync_InjectedDelegateField = IL2CPP.ResolveICall<XRMeshSubsystem.GenerateMeshAsync_InjectedDelegate>("UnityEngine.XR.XRMeshSubsystem::GenerateMeshAsync_Injected");
			XRMeshSubsystem.SetBoundingVolume_InjectedDelegateField = IL2CPP.ResolveICall<XRMeshSubsystem.SetBoundingVolume_InjectedDelegate>("UnityEngine.XR.XRMeshSubsystem::SetBoundingVolume_Injected");
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00007655 File Offset: 0x00005855
		public XRMeshSubsystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00007660 File Offset: 0x00005860
		public bool TryGetMeshInfos(List<MeshInfo> meshInfosOut)
		{
			bool flag = meshInfosOut == null;
			if (flag)
			{
				throw new ArgumentNullException("meshInfosOut");
			}
			return this.GetMeshInfosAsList(meshInfosOut);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000768C File Offset: 0x0000588C
		public bool GetMeshInfosAsList(List<MeshInfo> meshInfos)
		{
			return XRMeshSubsystem.GetMeshInfosAsListDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(meshInfos));
		}

		// Token: 0x0600022D RID: 557 RVA: 0x000076A8 File Offset: 0x000058A8
		public Il2CppStructArray<MeshInfo> GetMeshInfosAsFixedArray()
		{
			IntPtr intPtr = XRMeshSubsystem.GetMeshInfosAsFixedArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<MeshInfo>>(intPtr2) : null;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x000076DD File Offset: 0x000058DD
		public void GenerateMeshAsync(MeshId meshId, Mesh mesh, MeshCollider meshCollider, MeshVertexAttributes attributes, Action<MeshGenerationResult> onMeshGenerationComplete)
		{
			this.GenerateMeshAsync(meshId, mesh, meshCollider, attributes, onMeshGenerationComplete, MeshGenerationOptions.None);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x000076EF File Offset: 0x000058EF
		public void GenerateMeshAsync(MeshId meshId, Mesh mesh, MeshCollider meshCollider, MeshVertexAttributes attributes, Action<MeshGenerationResult> onMeshGenerationComplete, MeshGenerationOptions options)
		{
			this.GenerateMeshAsync_Injected(ref meshId, mesh, meshCollider, attributes, onMeshGenerationComplete, options);
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00007701 File Offset: 0x00005901
		// (set) Token: 0x06000231 RID: 561 RVA: 0x00007713 File Offset: 0x00005913
		public float meshDensity
		{
			get
			{
				return XRMeshSubsystem.get_meshDensityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				XRMeshSubsystem.set_meshDensityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00007729 File Offset: 0x00005929
		public bool SetBoundingVolume(Vector3 origin, Vector3 extents)
		{
			return this.SetBoundingVolume_Injected(ref origin, ref extents);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00002541 File Offset: 0x00000741
		public NativeArray<MeshTransform> GetUpdatedMeshTransforms(Allocator allocator)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00007735 File Offset: 0x00005935
		public IntPtr GetUpdatedMeshTransforms()
		{
			return XRMeshSubsystem.GetUpdatedMeshTransformsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00007747 File Offset: 0x00005947
		public void GenerateMeshAsync_Injected(ref MeshId meshId, Mesh mesh, MeshCollider meshCollider, MeshVertexAttributes attributes, Action<MeshGenerationResult> onMeshGenerationComplete, MeshGenerationOptions options)
		{
			XRMeshSubsystem.GenerateMeshAsync_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref meshId, IL2CPP.Il2CppObjectBaseToPtr(mesh), IL2CPP.Il2CppObjectBaseToPtr(meshCollider), attributes, IL2CPP.Il2CppObjectBaseToPtr(onMeshGenerationComplete), options);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00007780 File Offset: 0x00005980
		public bool SetBoundingVolume_Injected(ref Vector3 origin, ref Vector3 extents)
		{
			return XRMeshSubsystem.SetBoundingVolume_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref origin, ref extents);
		}

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_InvokeMeshReadyDelegate_Private_Void_MeshGenerationResult_Action_1_MeshGenerationResult_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000155 RID: 341
		private static readonly XRMeshSubsystem.GetMeshInfosAsListDelegate GetMeshInfosAsListDelegateField;

		// Token: 0x04000156 RID: 342
		private static readonly XRMeshSubsystem.GetMeshInfosAsFixedArrayDelegate GetMeshInfosAsFixedArrayDelegateField;

		// Token: 0x04000157 RID: 343
		private static readonly XRMeshSubsystem.get_meshDensityDelegate get_meshDensityDelegateField;

		// Token: 0x04000158 RID: 344
		private static readonly XRMeshSubsystem.set_meshDensityDelegate set_meshDensityDelegateField;

		// Token: 0x04000159 RID: 345
		private static readonly XRMeshSubsystem.GetUpdatedMeshTransformsDelegate GetUpdatedMeshTransformsDelegateField;

		// Token: 0x0400015A RID: 346
		private static readonly XRMeshSubsystem.GenerateMeshAsync_InjectedDelegate GenerateMeshAsync_InjectedDelegateField;

		// Token: 0x0400015B RID: 347
		private static readonly XRMeshSubsystem.SetBoundingVolume_InjectedDelegate SetBoundingVolume_InjectedDelegateField;

		// Token: 0x02000072 RID: 114
		[StructLayout(2)]
		public struct MeshTransformList
		{
			// Token: 0x06000237 RID: 567 RVA: 0x0000779C File Offset: 0x0000599C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172302, XrefRangeEnd = 1172304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRMeshSubsystem.MeshTransformList.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000238 RID: 568 RVA: 0x000077D0 File Offset: 0x000059D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172304, XrefRangeEnd = 1172306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Dispose(IntPtr self)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref self;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRMeshSubsystem.MeshTransformList.NativeMethodInfoPtr_Dispose_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000239 RID: 569 RVA: 0x00007818 File Offset: 0x00005A18
			// Note: this type is marked as 'beforefieldinit'.
			static MeshTransformList()
			{
				Il2CppClassPointerStore<XRMeshSubsystem.MeshTransformList>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XRMeshSubsystem>.NativeClassPtr, "MeshTransformList");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRMeshSubsystem.MeshTransformList>.NativeClassPtr);
				XRMeshSubsystem.MeshTransformList.NativeFieldInfoPtr_m_Self = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRMeshSubsystem.MeshTransformList>.NativeClassPtr, "m_Self");
				XRMeshSubsystem.MeshTransformList.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRMeshSubsystem.MeshTransformList>.NativeClassPtr, 100663395);
				XRMeshSubsystem.MeshTransformList.NativeMethodInfoPtr_Dispose_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRMeshSubsystem.MeshTransformList>.NativeClassPtr, 100663396);
			}

			// Token: 0x0600023A RID: 570 RVA: 0x0000787F File Offset: 0x00005A7F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XRMeshSubsystem.MeshTransformList>.NativeClassPtr, ref this));
			}

			// Token: 0x0400015C RID: 348
			private static readonly IntPtr NativeFieldInfoPtr_m_Self;

			// Token: 0x0400015D RID: 349
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x0400015E RID: 350
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Static_Void_IntPtr_0;

			// Token: 0x0400015F RID: 351
			[FieldOffset(0)]
			public readonly IntPtr m_Self;
		}

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x0600023C RID: 572
		private delegate bool GetMeshInfosAsListDelegate(IntPtr @this, IntPtr meshInfos);

		// Token: 0x02000074 RID: 116
		// (Invoke) Token: 0x0600023E RID: 574
		private delegate IntPtr GetMeshInfosAsFixedArrayDelegate(IntPtr @this);

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x06000240 RID: 576
		private delegate float get_meshDensityDelegate(IntPtr @this);

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x06000242 RID: 578
		private delegate void set_meshDensityDelegate(IntPtr @this, float value);

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x06000244 RID: 580
		private delegate IntPtr GetUpdatedMeshTransformsDelegate(IntPtr @this);

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x06000246 RID: 582
		private delegate void GenerateMeshAsync_InjectedDelegate(IntPtr @this, IntPtr meshId, IntPtr mesh, IntPtr meshCollider, MeshVertexAttributes attributes, IntPtr onMeshGenerationComplete, MeshGenerationOptions options);

		// Token: 0x02000079 RID: 121
		// (Invoke) Token: 0x06000248 RID: 584
		private delegate bool SetBoundingVolume_InjectedDelegate(IntPtr @this, IntPtr origin, IntPtr extents);
	}
}
