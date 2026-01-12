using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	public sealed class ParticleSystem : Component
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174117, XrefRangeEnd = 1174123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lifetime;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Emit_Public_Void_Vector3_Vector3_Single_Single_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020F0 File Offset: 0x000002F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174123, XrefRangeEnd = 1174125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Emit(ParticleSystem.Particle particle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref particle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Emit_Public_Void_Particle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002144 File Offset: 0x00000344
		public unsafe bool isPlaying
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1174127, RefRangeEnd = 1174129, XrefRangeStart = 1174125, XrefRangeEnd = 1174127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_get_isPlaying_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002194 File Offset: 0x00000394
		public unsafe int particleCount
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 1174131, RefRangeEnd = 1174154, XrefRangeStart = 1174129, XrefRangeEnd = 1174131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_get_particleCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0000305D File Offset: 0x0000125D
		// (set) Token: 0x06000005 RID: 5 RVA: 0x000021E4 File Offset: 0x000003E4
		public unsafe bool useAutoRandomSeed
		{
			get
			{
				return ParticleSystem.get_useAutoRandomSeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1174156, RefRangeEnd = 1174157, XrefRangeStart = 1174154, XrefRangeEnd = 1174156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_set_useAutoRandomSeed_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002238 File Offset: 0x00000438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174157, XrefRangeEnd = 1174159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticles([Out] Il2CppStructArray<ParticleSystem.Particle> particles, int size, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_SetParticles_Public_Void_Il2CppStructArray_1_Particle_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*particles = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022D0 File Offset: 0x000004D0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1174161, RefRangeEnd = 1174167, XrefRangeStart = 1174159, XrefRangeEnd = 1174161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticles([Out] Il2CppStructArray<ParticleSystem.Particle> particles, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_SetParticles_Public_Void_Il2CppStructArray_1_Particle_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*particles = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002354 File Offset: 0x00000554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174167, XrefRangeEnd = 1174169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetParticles([Out] Il2CppStructArray<ParticleSystem.Particle> particles, int size, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_GetParticles_Public_Int32_Il2CppStructArray_1_Particle_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*particles = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000023F8 File Offset: 0x000005F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174169, XrefRangeEnd = 1174171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetParticles([Out] Il2CppStructArray<ParticleSystem.Particle> particles, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_GetParticles_Public_Int32_Il2CppStructArray_1_Particle_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*particles = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000248C File Offset: 0x0000068C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1174173, RefRangeEnd = 1174179, XrefRangeStart = 1174171, XrefRangeEnd = 1174173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetParticles([Out] Il2CppStructArray<ParticleSystem.Particle> particles)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_GetParticles_Public_Int32_Il2CppStructArray_1_Particle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				*particles = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000250C File Offset: 0x0000070C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 1174181, RefRangeEnd = 1174201, XrefRangeStart = 1174179, XrefRangeEnd = 1174181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCustomParticleData(List<Vector4> customData, ParticleSystemCustomData streamIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(customData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref streamIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_SetCustomParticleData_Public_Void_List_1_Vector4_ParticleSystemCustomData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002578 File Offset: 0x00000778
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 1174203, RefRangeEnd = 1174229, XrefRangeStart = 1174201, XrefRangeEnd = 1174203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCustomParticleData(List<Vector4> customData, ParticleSystemCustomData streamIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(customData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref streamIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_GetCustomParticleData_Public_Int32_List_1_Vector4_ParticleSystemCustomData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000025F4 File Offset: 0x000007F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1174231, RefRangeEnd = 1174234, XrefRangeStart = 1174229, XrefRangeEnd = 1174231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Simulate(float t, bool withChildren, bool restart, bool fixedTimeStep)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withChildren;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref restart;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fixedTimeStep;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Simulate_Public_Void_Single_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002684 File Offset: 0x00000884
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174236, RefRangeEnd = 1174237, XrefRangeStart = 1174234, XrefRangeEnd = 1174236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play(bool withChildren)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref withChildren;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Play_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000026D8 File Offset: 0x000008D8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1174239, RefRangeEnd = 1174243, XrefRangeStart = 1174237, XrefRangeEnd = 1174239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Play_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000271C File Offset: 0x0000091C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174243, XrefRangeEnd = 1174245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pause(bool withChildren)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref withChildren;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Pause_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002770 File Offset: 0x00000970
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1174247, RefRangeEnd = 1174251, XrefRangeStart = 1174245, XrefRangeEnd = 1174247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000027B4 File Offset: 0x000009B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174251, XrefRangeEnd = 1174253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(bool withChildren)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref withChildren;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Clear_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002808 File Offset: 0x00000A08
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1174255, RefRangeEnd = 1174259, XrefRangeStart = 1174253, XrefRangeEnd = 1174255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000284C File Offset: 0x00000A4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174259, XrefRangeEnd = 1174261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Emit(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Emit_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000028A0 File Offset: 0x00000AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Emit_Internal(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Emit_Internal_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000028F4 File Offset: 0x00000AF4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1174263, RefRangeEnd = 1174270, XrefRangeStart = 1174261, XrefRangeEnd = 1174263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Emit(ParticleSystem.EmitParams emitParams, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref emitParams;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Emit_Public_Void_EmitParams_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000295C File Offset: 0x00000B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174270, XrefRangeEnd = 1174272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitOld_Internal(ref ParticleSystem.Particle particle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &particle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_EmitOld_Internal_Private_Void_byref_Particle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000029B4 File Offset: 0x00000BB4
		public unsafe ParticleSystem.MainModule main
		{
			[CallerCount(89)]
			[CachedScanResults(RefRangeStart = 969967, RefRangeEnd = 970056, XrefRangeStart = 969967, XrefRangeEnd = 970056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_get_main_Public_get_MainModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ParticleSystem.MainModule(intPtr);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002A00 File Offset: 0x00000C00
		public unsafe ParticleSystem.EmissionModule emission
		{
			[CallerCount(89)]
			[CachedScanResults(RefRangeStart = 969967, RefRangeEnd = 970056, XrefRangeStart = 969967, XrefRangeEnd = 970056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_get_emission_Public_get_EmissionModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ParticleSystem.EmissionModule(intPtr);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002A4C File Offset: 0x00000C4C
		public unsafe ParticleSystem.ShapeModule shape
		{
			[CallerCount(89)]
			[CachedScanResults(RefRangeStart = 969967, RefRangeEnd = 970056, XrefRangeStart = 969967, XrefRangeEnd = 970056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_get_shape_Public_get_ShapeModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ParticleSystem.ShapeModule(intPtr);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002A98 File Offset: 0x00000C98
		public unsafe ParticleSystem.ColorOverLifetimeModule colorOverLifetime
		{
			[CallerCount(89)]
			[CachedScanResults(RefRangeStart = 969967, RefRangeEnd = 970056, XrefRangeStart = 969967, XrefRangeEnd = 970056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_get_colorOverLifetime_Public_get_ColorOverLifetimeModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ParticleSystem.ColorOverLifetimeModule(intPtr);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002AE4 File Offset: 0x00000CE4
		public unsafe ParticleSystem.NoiseModule noise
		{
			[CallerCount(89)]
			[CachedScanResults(RefRangeStart = 969967, RefRangeEnd = 970056, XrefRangeStart = 969967, XrefRangeEnd = 970056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_get_noise_Public_get_NoiseModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ParticleSystem.NoiseModule(intPtr);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002B30 File Offset: 0x00000D30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174272, XrefRangeEnd = 1174274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Emit_Injected(ref ParticleSystem.EmitParams emitParams, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &emitParams;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NativeMethodInfoPtr_Emit_Injected_Private_Void_byref_EmitParams_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002B98 File Offset: 0x00000D98
		// Note: this type is marked as 'beforefieldinit'.
		static ParticleSystem()
		{
			Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.ParticleSystemModule.dll", "UnityEngine", "ParticleSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr);
			ParticleSystem.NativeMethodInfoPtr_Emit_Public_Void_Vector3_Vector3_Single_Single_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663297);
			ParticleSystem.NativeMethodInfoPtr_Emit_Public_Void_Particle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663298);
			ParticleSystem.NativeMethodInfoPtr_get_isPlaying_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663299);
			ParticleSystem.NativeMethodInfoPtr_get_particleCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663300);
			ParticleSystem.NativeMethodInfoPtr_set_useAutoRandomSeed_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663301);
			ParticleSystem.NativeMethodInfoPtr_SetParticles_Public_Void_Il2CppStructArray_1_Particle_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663302);
			ParticleSystem.NativeMethodInfoPtr_SetParticles_Public_Void_Il2CppStructArray_1_Particle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663303);
			ParticleSystem.NativeMethodInfoPtr_GetParticles_Public_Int32_Il2CppStructArray_1_Particle_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663304);
			ParticleSystem.NativeMethodInfoPtr_GetParticles_Public_Int32_Il2CppStructArray_1_Particle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663305);
			ParticleSystem.NativeMethodInfoPtr_GetParticles_Public_Int32_Il2CppStructArray_1_Particle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663306);
			ParticleSystem.NativeMethodInfoPtr_SetCustomParticleData_Public_Void_List_1_Vector4_ParticleSystemCustomData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663307);
			ParticleSystem.NativeMethodInfoPtr_GetCustomParticleData_Public_Int32_List_1_Vector4_ParticleSystemCustomData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663308);
			ParticleSystem.NativeMethodInfoPtr_Simulate_Public_Void_Single_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663309);
			ParticleSystem.NativeMethodInfoPtr_Play_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663310);
			ParticleSystem.NativeMethodInfoPtr_Play_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663311);
			ParticleSystem.NativeMethodInfoPtr_Pause_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663312);
			ParticleSystem.NativeMethodInfoPtr_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663313);
			ParticleSystem.NativeMethodInfoPtr_Clear_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663314);
			ParticleSystem.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663315);
			ParticleSystem.NativeMethodInfoPtr_Emit_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663316);
			ParticleSystem.NativeMethodInfoPtr_Emit_Internal_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663317);
			ParticleSystem.NativeMethodInfoPtr_Emit_Public_Void_EmitParams_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663318);
			ParticleSystem.NativeMethodInfoPtr_EmitOld_Internal_Private_Void_byref_Particle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663319);
			ParticleSystem.NativeMethodInfoPtr_get_main_Public_get_MainModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663320);
			ParticleSystem.NativeMethodInfoPtr_get_emission_Public_get_EmissionModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663321);
			ParticleSystem.NativeMethodInfoPtr_get_shape_Public_get_ShapeModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663322);
			ParticleSystem.NativeMethodInfoPtr_get_colorOverLifetime_Public_get_ColorOverLifetimeModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663323);
			ParticleSystem.NativeMethodInfoPtr_get_noise_Public_get_NoiseModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663324);
			ParticleSystem.NativeMethodInfoPtr_Emit_Injected_Private_Void_byref_EmitParams_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, 100663325);
			ParticleSystem.get_isEmittingDelegateField = IL2CPP.ResolveICall<ParticleSystem.get_isEmittingDelegate>("UnityEngine.ParticleSystem::get_isEmitting");
			ParticleSystem.get_isStoppedDelegateField = IL2CPP.ResolveICall<ParticleSystem.get_isStoppedDelegate>("UnityEngine.ParticleSystem::get_isStopped");
			ParticleSystem.get_isPausedDelegateField = IL2CPP.ResolveICall<ParticleSystem.get_isPausedDelegate>("UnityEngine.ParticleSystem::get_isPaused");
			ParticleSystem.get_timeDelegateField = IL2CPP.ResolveICall<ParticleSystem.get_timeDelegate>("UnityEngine.ParticleSystem::get_time");
			ParticleSystem.set_timeDelegateField = IL2CPP.ResolveICall<ParticleSystem.set_timeDelegate>("UnityEngine.ParticleSystem::set_time");
			ParticleSystem.get_randomSeedDelegateField = IL2CPP.ResolveICall<ParticleSystem.get_randomSeedDelegate>("UnityEngine.ParticleSystem::get_randomSeed");
			ParticleSystem.set_randomSeedDelegateField = IL2CPP.ResolveICall<ParticleSystem.set_randomSeedDelegate>("UnityEngine.ParticleSystem::set_randomSeed");
			ParticleSystem.get_useAutoRandomSeedDelegateField = IL2CPP.ResolveICall<ParticleSystem.get_useAutoRandomSeedDelegate>("UnityEngine.ParticleSystem::get_useAutoRandomSeed");
			ParticleSystem.get_proceduralSimulationSupportedDelegateField = IL2CPP.ResolveICall<ParticleSystem.get_proceduralSimulationSupportedDelegate>("UnityEngine.ParticleSystem::get_proceduralSimulationSupported");
			ParticleSystem.GetParticleCurrentSizeDelegateField = IL2CPP.ResolveICall<ParticleSystem.GetParticleCurrentSizeDelegate>("UnityEngine.ParticleSystem::GetParticleCurrentSize");
			ParticleSystem.GetParticleMeshIndexDelegateField = IL2CPP.ResolveICall<ParticleSystem.GetParticleMeshIndexDelegate>("UnityEngine.ParticleSystem::GetParticleMeshIndex");
			ParticleSystem.SetParticlesWithNativeArrayDelegateField = IL2CPP.ResolveICall<ParticleSystem.SetParticlesWithNativeArrayDelegate>("UnityEngine.ParticleSystem::SetParticlesWithNativeArray");
			ParticleSystem.GetParticlesWithNativeArrayDelegateField = IL2CPP.ResolveICall<ParticleSystem.GetParticlesWithNativeArrayDelegate>("UnityEngine.ParticleSystem::GetParticlesWithNativeArray");
			ParticleSystem.StopDelegateField = IL2CPP.ResolveICall<ParticleSystem.StopDelegate>("UnityEngine.ParticleSystem::Stop");
			ParticleSystem.IsAliveDelegateField = IL2CPP.ResolveICall<ParticleSystem.IsAliveDelegate>("UnityEngine.ParticleSystem::IsAlive");
			ParticleSystem.TriggerSubEmitterDelegateField = IL2CPP.ResolveICall<ParticleSystem.TriggerSubEmitterDelegate>("UnityEngine.ParticleSystem::TriggerSubEmitter");
			ParticleSystem.ResetPreMappedBufferMemoryDelegateField = IL2CPP.ResolveICall<ParticleSystem.ResetPreMappedBufferMemoryDelegate>("UnityEngine.ParticleSystem::ResetPreMappedBufferMemory");
			ParticleSystem.SetMaximumPreMappedBufferCountsDelegateField = IL2CPP.ResolveICall<ParticleSystem.SetMaximumPreMappedBufferCountsDelegate>("UnityEngine.ParticleSystem::SetMaximumPreMappedBufferCounts");
			ParticleSystem.AllocateAxisOfRotationAttributeDelegateField = IL2CPP.ResolveICall<ParticleSystem.AllocateAxisOfRotationAttributeDelegate>("UnityEngine.ParticleSystem::AllocateAxisOfRotationAttribute");
			ParticleSystem.AllocateMeshIndexAttributeDelegateField = IL2CPP.ResolveICall<ParticleSystem.AllocateMeshIndexAttributeDelegate>("UnityEngine.ParticleSystem::AllocateMeshIndexAttribute");
			ParticleSystem.AllocateCustomDataAttributeDelegateField = IL2CPP.ResolveICall<ParticleSystem.AllocateCustomDataAttributeDelegate>("UnityEngine.ParticleSystem::AllocateCustomDataAttribute");
			ParticleSystem.GetManagedJobDataDelegateField = IL2CPP.ResolveICall<ParticleSystem.GetManagedJobDataDelegate>("UnityEngine.ParticleSystem::GetManagedJobData");
			ParticleSystem.GetParticleCurrentSize3D_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystem.GetParticleCurrentSize3D_InjectedDelegate>("UnityEngine.ParticleSystem::GetParticleCurrentSize3D_Injected");
			ParticleSystem.GetParticleCurrentColor_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystem.GetParticleCurrentColor_InjectedDelegate>("UnityEngine.ParticleSystem::GetParticleCurrentColor_Injected");
			ParticleSystem.GetPlaybackState_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystem.GetPlaybackState_InjectedDelegate>("UnityEngine.ParticleSystem::GetPlaybackState_Injected");
			ParticleSystem.SetPlaybackState_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystem.SetPlaybackState_InjectedDelegate>("UnityEngine.ParticleSystem::SetPlaybackState_Injected");
			ParticleSystem.TriggerSubEmitterForParticle_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystem.TriggerSubEmitterForParticle_InjectedDelegate>("UnityEngine.ParticleSystem::TriggerSubEmitterForParticle_Injected");
			ParticleSystem.GetManagedJobHandle_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystem.GetManagedJobHandle_InjectedDelegate>("UnityEngine.ParticleSystem::GetManagedJobHandle_Injected");
			ParticleSystem.SetManagedJobHandle_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystem.SetManagedJobHandle_InjectedDelegate>("UnityEngine.ParticleSystem::SetManagedJobHandle_Injected");
			ParticleSystem.ScheduleManagedJob_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystem.ScheduleManagedJob_InjectedDelegate>("UnityEngine.ParticleSystem::ScheduleManagedJob_Injected");
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002FCE File Offset: 0x000011CE
		public ParticleSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002FD7 File Offset: 0x000011D7
		public bool isEmitting
		{
			get
			{
				return ParticleSystem.get_isEmittingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002FE9 File Offset: 0x000011E9
		public bool isStopped
		{
			get
			{
				return ParticleSystem.get_isStoppedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002FFB File Offset: 0x000011FB
		public bool isPaused
		{
			get
			{
				return ParticleSystem.get_isPausedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000300D File Offset: 0x0000120D
		// (set) Token: 0x06000024 RID: 36 RVA: 0x0000301F File Offset: 0x0000121F
		public float time
		{
			get
			{
				return ParticleSystem.get_timeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystem.set_timeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00003035 File Offset: 0x00001235
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00003047 File Offset: 0x00001247
		public uint randomSeed
		{
			get
			{
				return ParticleSystem.get_randomSeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystem.set_randomSeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000306F File Offset: 0x0000126F
		public bool proceduralSimulationSupported
		{
			get
			{
				return ParticleSystem.get_proceduralSimulationSupportedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003081 File Offset: 0x00001281
		public float GetParticleCurrentSize(ref ParticleSystem.Particle particle)
		{
			return ParticleSystem.GetParticleCurrentSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref particle);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003098 File Offset: 0x00001298
		public Vector3 GetParticleCurrentSize3D(ref ParticleSystem.Particle particle)
		{
			Vector3 vector;
			this.GetParticleCurrentSize3D_Injected(ref particle, out vector);
			return vector;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000030B0 File Offset: 0x000012B0
		public Color32 GetParticleCurrentColor(ref ParticleSystem.Particle particle)
		{
			Color32 color;
			this.GetParticleCurrentColor_Injected(ref particle, out color);
			return color;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000030C7 File Offset: 0x000012C7
		public int GetParticleMeshIndex(ref ParticleSystem.Particle particle)
		{
			return ParticleSystem.GetParticleMeshIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref particle);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000030DD File Offset: 0x000012DD
		public void SetParticles([Out] Il2CppStructArray<ParticleSystem.Particle> particles)
		{
			this.SetParticles(particles, -1);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000030E9 File Offset: 0x000012E9
		public void SetParticlesWithNativeArray(IntPtr particles, int particlesLength, int size, int offset)
		{
			ParticleSystem.SetParticlesWithNativeArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), particles, particlesLength, size, offset);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000310B File Offset: 0x0000130B
		public void SetParticles([Out] NativeArray<ParticleSystem.Particle> particles, int size, int offset)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003118 File Offset: 0x00001318
		public void SetParticles([Out] NativeArray<ParticleSystem.Particle> particles, int size)
		{
			this.SetParticles(particles, size, 0);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003125 File Offset: 0x00001325
		public void SetParticles([Out] NativeArray<ParticleSystem.Particle> particles)
		{
			this.SetParticles(particles, -1);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003131 File Offset: 0x00001331
		public int GetParticlesWithNativeArray(IntPtr particles, int particlesLength, int size, int offset)
		{
			return ParticleSystem.GetParticlesWithNativeArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), particles, particlesLength, size, offset);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000310B File Offset: 0x0000130B
		public int GetParticles([Out] NativeArray<ParticleSystem.Particle> particles, int size, int offset)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003154 File Offset: 0x00001354
		public int GetParticles([Out] NativeArray<ParticleSystem.Particle> particles, int size)
		{
			return this.GetParticles(particles, size, 0);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003170 File Offset: 0x00001370
		public int GetParticles([Out] NativeArray<ParticleSystem.Particle> particles)
		{
			return this.GetParticles(particles, -1);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000318C File Offset: 0x0000138C
		public ParticleSystem.PlaybackState GetPlaybackState()
		{
			ParticleSystem.PlaybackState playbackState;
			this.GetPlaybackState_Injected(out playbackState);
			return playbackState;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000031A2 File Offset: 0x000013A2
		public void SetPlaybackState(ParticleSystem.PlaybackState playbackState)
		{
			this.SetPlaybackState_Injected(ref playbackState);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000031AC File Offset: 0x000013AC
		public void Simulate(float t, bool withChildren, bool restart)
		{
			this.Simulate(t, withChildren, restart, true);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000031BA File Offset: 0x000013BA
		public void Simulate(float t, bool withChildren)
		{
			this.Simulate(t, withChildren, true);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000031C7 File Offset: 0x000013C7
		public void Simulate(float t)
		{
			this.Simulate(t, true);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000031D3 File Offset: 0x000013D3
		public void Stop(bool withChildren, ParticleSystemStopBehavior stopBehavior)
		{
			ParticleSystem.StopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), withChildren, stopBehavior);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000031ED File Offset: 0x000013ED
		public void Stop(bool withChildren)
		{
			this.Stop(withChildren, ParticleSystemStopBehavior.StopEmitting);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000031F9 File Offset: 0x000013F9
		public void Stop()
		{
			this.Stop(true);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003204 File Offset: 0x00001404
		public bool IsAlive(bool withChildren)
		{
			return ParticleSystem.IsAliveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), withChildren);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000321C File Offset: 0x0000141C
		public bool IsAlive()
		{
			return this.IsAlive(true);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003235 File Offset: 0x00001435
		public void TriggerSubEmitter(int subEmitterIndex)
		{
			this.TriggerSubEmitter(subEmitterIndex, null);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003241 File Offset: 0x00001441
		public void TriggerSubEmitter(int subEmitterIndex, ref ParticleSystem.Particle particle)
		{
			this.TriggerSubEmitterForParticle(subEmitterIndex, particle);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003252 File Offset: 0x00001452
		public void TriggerSubEmitterForParticle(int subEmitterIndex, ParticleSystem.Particle particle)
		{
			this.TriggerSubEmitterForParticle_Injected(subEmitterIndex, ref particle);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000325D File Offset: 0x0000145D
		public void TriggerSubEmitter(int subEmitterIndex, List<ParticleSystem.Particle> particles)
		{
			ParticleSystem.TriggerSubEmitterDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), subEmitterIndex, IL2CPP.Il2CppObjectBaseToPtr(particles));
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000327C File Offset: 0x0000147C
		public static void ResetPreMappedBufferMemory()
		{
			ParticleSystem.ResetPreMappedBufferMemoryDelegateField();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003288 File Offset: 0x00001488
		public static void SetMaximumPreMappedBufferCounts(int vertexBuffersCount, int indexBuffersCount)
		{
			ParticleSystem.SetMaximumPreMappedBufferCountsDelegateField(vertexBuffersCount, indexBuffersCount);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000329C File Offset: 0x0000149C
		public void AllocateAxisOfRotationAttribute()
		{
			ParticleSystem.AllocateAxisOfRotationAttributeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000032AE File Offset: 0x000014AE
		public void AllocateMeshIndexAttribute()
		{
			ParticleSystem.AllocateMeshIndexAttributeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000032C0 File Offset: 0x000014C0
		public void AllocateCustomDataAttribute(ParticleSystemCustomData stream)
		{
			ParticleSystem.AllocateCustomDataAttributeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), stream);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000032D8 File Offset: 0x000014D8
		public unsafe void* GetManagedJobData()
		{
			IntPtr intPtr = ParticleSystem.GetManagedJobDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003310 File Offset: 0x00001510
		public JobHandle GetManagedJobHandle()
		{
			JobHandle jobHandle;
			this.GetManagedJobHandle_Injected(out jobHandle);
			return jobHandle;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003326 File Offset: 0x00001526
		public void SetManagedJobHandle(JobHandle handle)
		{
			this.SetManagedJobHandle_Injected(ref handle);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003330 File Offset: 0x00001530
		public unsafe static JobHandle ScheduleManagedJob(ref JobsUtility.JobScheduleParameters parameters, void* additionalData)
		{
			JobHandle jobHandle;
			ParticleSystem.ScheduleManagedJob_Injected(ref parameters, additionalData, out jobHandle);
			return jobHandle;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003348 File Offset: 0x00001548
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00003368 File Offset: 0x00001568
		public float startDelay
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.startDelayMultiplier;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.startDelayMultiplier = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003388 File Offset: 0x00001588
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000033A8 File Offset: 0x000015A8
		public bool loop
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.loop;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.loop = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000033C8 File Offset: 0x000015C8
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000033E8 File Offset: 0x000015E8
		public bool playOnAwake
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.playOnAwake;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.playOnAwake = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003408 File Offset: 0x00001608
		public float duration
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.duration;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003428 File Offset: 0x00001628
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00003448 File Offset: 0x00001648
		public float playbackSpeed
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.simulationSpeed;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.simulationSpeed = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00003488 File Offset: 0x00001688
		public bool enableEmission
		{
			get
			{
				ParticleSystem.EmissionModule emission = this.emission;
				return emission.enabled;
			}
			set
			{
				ParticleSystem.EmissionModule emission = this.emission;
				emission.enabled = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000058 RID: 88 RVA: 0x000034A8 File Offset: 0x000016A8
		// (set) Token: 0x06000059 RID: 89 RVA: 0x000034C8 File Offset: 0x000016C8
		public float emissionRate
		{
			get
			{
				ParticleSystem.EmissionModule emission = this.emission;
				return emission.rateOverTimeMultiplier;
			}
			set
			{
				ParticleSystem.EmissionModule emission = this.emission;
				emission.rateOverTime = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000034EC File Offset: 0x000016EC
		// (set) Token: 0x0600005B RID: 91 RVA: 0x0000350C File Offset: 0x0000170C
		public float startSpeed
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.startSpeedMultiplier;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.startSpeedMultiplier = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600005C RID: 92 RVA: 0x0000352C File Offset: 0x0000172C
		// (set) Token: 0x0600005D RID: 93 RVA: 0x0000354C File Offset: 0x0000174C
		public float startSize
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.startSizeMultiplier;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.startSizeMultiplier = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600005E RID: 94 RVA: 0x0000356C File Offset: 0x0000176C
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003594 File Offset: 0x00001794
		public Color startColor
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				ParticleSystem.MinMaxGradient startColor = main.startColor;
				return startColor.color;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.startColor = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000035B8 File Offset: 0x000017B8
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000035D8 File Offset: 0x000017D8
		public float startRotation
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.startRotationMultiplier;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.startRotationMultiplier = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000035F8 File Offset: 0x000017F8
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000363C File Offset: 0x0000183C
		public Vector3 startRotation3D
		{
			get
			{
				ParticleSystem.MainModule mainModule = this.main;
				float startRotationXMultiplier = mainModule.startRotationXMultiplier;
				mainModule = this.main;
				float startRotationYMultiplier = mainModule.startRotationYMultiplier;
				mainModule = this.main;
				return new Vector3(startRotationXMultiplier, startRotationYMultiplier, mainModule.startRotationZMultiplier);
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.startRotationXMultiplier = value.x;
				main.startRotationYMultiplier = value.y;
				main.startRotationZMultiplier = value.z;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000064 RID: 100 RVA: 0x0000367C File Offset: 0x0000187C
		// (set) Token: 0x06000065 RID: 101 RVA: 0x0000369C File Offset: 0x0000189C
		public float startLifetime
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.startLifetimeMultiplier;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.startLifetimeMultiplier = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000036BC File Offset: 0x000018BC
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000036DC File Offset: 0x000018DC
		public float gravityModifier
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.gravityModifierMultiplier;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.gravityModifierMultiplier = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000036FC File Offset: 0x000018FC
		// (set) Token: 0x06000069 RID: 105 RVA: 0x0000371C File Offset: 0x0000191C
		public int maxParticles
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.maxParticles;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.maxParticles = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000373C File Offset: 0x0000193C
		// (set) Token: 0x0600006B RID: 107 RVA: 0x0000375C File Offset: 0x0000195C
		public ParticleSystemSimulationSpace simulationSpace
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.simulationSpace;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.simulationSpace = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600006C RID: 108 RVA: 0x0000377C File Offset: 0x0000197C
		// (set) Token: 0x0600006D RID: 109 RVA: 0x0000379C File Offset: 0x0000199C
		public ParticleSystemScalingMode scalingMode
		{
			get
			{
				ParticleSystem.MainModule main = this.main;
				return main.scalingMode;
			}
			set
			{
				ParticleSystem.MainModule main = this.main;
				main.scalingMode = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000037BC File Offset: 0x000019BC
		public bool automaticCullingEnabled
		{
			get
			{
				return this.proceduralSimulationSupported;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000037D4 File Offset: 0x000019D4
		public void GetParticleCurrentSize3D_Injected(ref ParticleSystem.Particle particle, out Vector3 ret)
		{
			ParticleSystem.GetParticleCurrentSize3D_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref particle, out ret);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000037EE File Offset: 0x000019EE
		public void GetParticleCurrentColor_Injected(ref ParticleSystem.Particle particle, out Color32 ret)
		{
			ParticleSystem.GetParticleCurrentColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref particle, out ret);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003808 File Offset: 0x00001A08
		public void GetPlaybackState_Injected(out ParticleSystem.PlaybackState ret)
		{
			ParticleSystem.GetPlaybackState_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000381E File Offset: 0x00001A1E
		public void SetPlaybackState_Injected(ref ParticleSystem.PlaybackState playbackState)
		{
			ParticleSystem.SetPlaybackState_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref playbackState);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003834 File Offset: 0x00001A34
		public void TriggerSubEmitterForParticle_Injected(int subEmitterIndex, ref ParticleSystem.Particle particle)
		{
			ParticleSystem.TriggerSubEmitterForParticle_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), subEmitterIndex, ref particle);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000384E File Offset: 0x00001A4E
		public void GetManagedJobHandle_Injected(out JobHandle ret)
		{
			ParticleSystem.GetManagedJobHandle_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003864 File Offset: 0x00001A64
		public void SetManagedJobHandle_Injected(ref JobHandle handle)
		{
			ParticleSystem.SetManagedJobHandle_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref handle);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000387A File Offset: 0x00001A7A
		public unsafe static void ScheduleManagedJob_Injected(ref JobsUtility.JobScheduleParameters parameters, void* additionalData, out JobHandle ret)
		{
			ParticleSystem.ScheduleManagedJob_InjectedDelegateField(ref parameters, IL2CPP.Il2CppObjectBaseToPtr(additionalData), out ret);
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr_Emit_Public_Void_Vector3_Vector3_Single_Single_Color32_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_Emit_Public_Void_Particle_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_get_isPlaying_Public_get_Boolean_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_get_particleCount_Public_get_Int32_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_set_useAutoRandomSeed_Public_set_Void_Boolean_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_SetParticles_Public_Void_Il2CppStructArray_1_Particle_Int32_Int32_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_SetParticles_Public_Void_Il2CppStructArray_1_Particle_Int32_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_GetParticles_Public_Int32_Il2CppStructArray_1_Particle_Int32_Int32_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_GetParticles_Public_Int32_Il2CppStructArray_1_Particle_Int32_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_GetParticles_Public_Int32_Il2CppStructArray_1_Particle_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_SetCustomParticleData_Public_Void_List_1_Vector4_ParticleSystemCustomData_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomParticleData_Public_Int32_List_1_Vector4_ParticleSystemCustomData_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_Simulate_Public_Void_Single_Boolean_Boolean_Boolean_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_Boolean_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_Boolean_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_Boolean_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_Emit_Public_Void_Int32_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_Emit_Internal_Private_Void_Int32_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_Emit_Public_Void_EmitParams_Int32_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_EmitOld_Internal_Private_Void_byref_Particle_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_get_main_Public_get_MainModule_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_get_emission_Public_get_EmissionModule_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_get_shape_Public_get_ShapeModule_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_get_colorOverLifetime_Public_get_ColorOverLifetimeModule_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_get_noise_Public_get_NoiseModule_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_Emit_Injected_Private_Void_byref_EmitParams_Int32_0;

		// Token: 0x0400001E RID: 30
		private static readonly ParticleSystem.get_isEmittingDelegate get_isEmittingDelegateField;

		// Token: 0x0400001F RID: 31
		private static readonly ParticleSystem.get_isStoppedDelegate get_isStoppedDelegateField;

		// Token: 0x04000020 RID: 32
		private static readonly ParticleSystem.get_isPausedDelegate get_isPausedDelegateField;

		// Token: 0x04000021 RID: 33
		private static readonly ParticleSystem.get_timeDelegate get_timeDelegateField;

		// Token: 0x04000022 RID: 34
		private static readonly ParticleSystem.set_timeDelegate set_timeDelegateField;

		// Token: 0x04000023 RID: 35
		private static readonly ParticleSystem.get_randomSeedDelegate get_randomSeedDelegateField;

		// Token: 0x04000024 RID: 36
		private static readonly ParticleSystem.set_randomSeedDelegate set_randomSeedDelegateField;

		// Token: 0x04000025 RID: 37
		private static readonly ParticleSystem.get_useAutoRandomSeedDelegate get_useAutoRandomSeedDelegateField;

		// Token: 0x04000026 RID: 38
		private static readonly ParticleSystem.get_proceduralSimulationSupportedDelegate get_proceduralSimulationSupportedDelegateField;

		// Token: 0x04000027 RID: 39
		private static readonly ParticleSystem.GetParticleCurrentSizeDelegate GetParticleCurrentSizeDelegateField;

		// Token: 0x04000028 RID: 40
		private static readonly ParticleSystem.GetParticleMeshIndexDelegate GetParticleMeshIndexDelegateField;

		// Token: 0x04000029 RID: 41
		private static readonly ParticleSystem.SetParticlesWithNativeArrayDelegate SetParticlesWithNativeArrayDelegateField;

		// Token: 0x0400002A RID: 42
		private static readonly ParticleSystem.GetParticlesWithNativeArrayDelegate GetParticlesWithNativeArrayDelegateField;

		// Token: 0x0400002B RID: 43
		private static readonly ParticleSystem.StopDelegate StopDelegateField;

		// Token: 0x0400002C RID: 44
		private static readonly ParticleSystem.IsAliveDelegate IsAliveDelegateField;

		// Token: 0x0400002D RID: 45
		private static readonly ParticleSystem.TriggerSubEmitterDelegate TriggerSubEmitterDelegateField;

		// Token: 0x0400002E RID: 46
		private static readonly ParticleSystem.ResetPreMappedBufferMemoryDelegate ResetPreMappedBufferMemoryDelegateField;

		// Token: 0x0400002F RID: 47
		private static readonly ParticleSystem.SetMaximumPreMappedBufferCountsDelegate SetMaximumPreMappedBufferCountsDelegateField;

		// Token: 0x04000030 RID: 48
		private static readonly ParticleSystem.AllocateAxisOfRotationAttributeDelegate AllocateAxisOfRotationAttributeDelegateField;

		// Token: 0x04000031 RID: 49
		private static readonly ParticleSystem.AllocateMeshIndexAttributeDelegate AllocateMeshIndexAttributeDelegateField;

		// Token: 0x04000032 RID: 50
		private static readonly ParticleSystem.AllocateCustomDataAttributeDelegate AllocateCustomDataAttributeDelegateField;

		// Token: 0x04000033 RID: 51
		private static readonly ParticleSystem.GetManagedJobDataDelegate GetManagedJobDataDelegateField;

		// Token: 0x04000034 RID: 52
		private static readonly ParticleSystem.GetParticleCurrentSize3D_InjectedDelegate GetParticleCurrentSize3D_InjectedDelegateField;

		// Token: 0x04000035 RID: 53
		private static readonly ParticleSystem.GetParticleCurrentColor_InjectedDelegate GetParticleCurrentColor_InjectedDelegateField;

		// Token: 0x04000036 RID: 54
		private static readonly ParticleSystem.GetPlaybackState_InjectedDelegate GetPlaybackState_InjectedDelegateField;

		// Token: 0x04000037 RID: 55
		private static readonly ParticleSystem.SetPlaybackState_InjectedDelegate SetPlaybackState_InjectedDelegateField;

		// Token: 0x04000038 RID: 56
		private static readonly ParticleSystem.TriggerSubEmitterForParticle_InjectedDelegate TriggerSubEmitterForParticle_InjectedDelegateField;

		// Token: 0x04000039 RID: 57
		private static readonly ParticleSystem.GetManagedJobHandle_InjectedDelegate GetManagedJobHandle_InjectedDelegateField;

		// Token: 0x0400003A RID: 58
		private static readonly ParticleSystem.SetManagedJobHandle_InjectedDelegate SetManagedJobHandle_InjectedDelegateField;

		// Token: 0x0400003B RID: 59
		private static readonly ParticleSystem.ScheduleManagedJob_InjectedDelegate ScheduleManagedJob_InjectedDelegateField;

		// Token: 0x02000003 RID: 3
		public sealed class MainModule : ValueType
		{
			// Token: 0x06000077 RID: 119 RVA: 0x00003898 File Offset: 0x00001A98
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MainModule(ParticleSystem particleSystem)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(particleSystem);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000078 RID: 120 RVA: 0x00003900 File Offset: 0x00001B00
			// (set) Token: 0x06000079 RID: 121 RVA: 0x00003950 File Offset: 0x00001B50
			public unsafe ParticleSystem.MinMaxCurve startLifetime
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173851, RefRangeEnd = 1173852, XrefRangeStart = 1173849, XrefRangeEnd = 1173851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_get_startLifetime_Public_get_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ParticleSystem.MinMaxCurve(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173854, RefRangeEnd = 1173855, XrefRangeStart = 1173852, XrefRangeEnd = 1173854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_startLifetime_Public_set_Void_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x0600007A RID: 122 RVA: 0x000039B4 File Offset: 0x00001BB4
			// (set) Token: 0x0600007B RID: 123 RVA: 0x00003A04 File Offset: 0x00001C04
			public unsafe ParticleSystem.MinMaxCurve startSpeed
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173857, RefRangeEnd = 1173858, XrefRangeStart = 1173855, XrefRangeEnd = 1173857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_get_startSpeed_Public_get_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ParticleSystem.MinMaxCurve(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173860, RefRangeEnd = 1173861, XrefRangeStart = 1173858, XrefRangeEnd = 1173860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_startSpeed_Public_set_Void_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600007C RID: 124 RVA: 0x00003A68 File Offset: 0x00001C68
			// (set) Token: 0x0600007D RID: 125 RVA: 0x00003AB8 File Offset: 0x00001CB8
			public unsafe ParticleSystem.MinMaxCurve startSize
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173863, RefRangeEnd = 1173864, XrefRangeStart = 1173861, XrefRangeEnd = 1173863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_get_startSize_Public_get_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ParticleSystem.MinMaxCurve(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173866, RefRangeEnd = 1173867, XrefRangeStart = 1173864, XrefRangeEnd = 1173866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_startSize_Public_set_Void_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600007E RID: 126 RVA: 0x00003B1C File Offset: 0x00001D1C
			// (set) Token: 0x0600007F RID: 127 RVA: 0x00003B6C File Offset: 0x00001D6C
			public unsafe ParticleSystem.MinMaxGradient startColor
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173869, RefRangeEnd = 1173870, XrefRangeStart = 1173867, XrefRangeEnd = 1173869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_get_startColor_Public_get_MinMaxGradient_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ParticleSystem.MinMaxGradient(intPtr);
				}
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 1173872, RefRangeEnd = 1173883, XrefRangeStart = 1173870, XrefRangeEnd = 1173872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_startColor_Public_set_Void_MinMaxGradient_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000026 RID: 38
			// (set) Token: 0x06000080 RID: 128 RVA: 0x00003BD0 File Offset: 0x00001DD0
			public unsafe float simulationSpeed
			{
				[CallerCount(9)]
				[CachedScanResults(RefRangeStart = 1173885, RefRangeEnd = 1173894, XrefRangeStart = 1173883, XrefRangeEnd = 1173885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_simulationSpeed_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x06000081 RID: 129 RVA: 0x00003C2C File Offset: 0x00001E2C
			// (set) Token: 0x06000082 RID: 130 RVA: 0x00003C84 File Offset: 0x00001E84
			public unsafe int maxParticles
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173896, RefRangeEnd = 1173897, XrefRangeStart = 1173894, XrefRangeEnd = 1173896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_get_maxParticles_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173899, RefRangeEnd = 1173900, XrefRangeStart = 1173897, XrefRangeEnd = 1173899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_maxParticles_Public_set_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000083 RID: 131 RVA: 0x00003CE0 File Offset: 0x00001EE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173900, XrefRangeEnd = 1173902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void get_startLifetime_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_get_startLifetime_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				ret = ((intPtr4 == 0) ? null : new ParticleSystem.MinMaxCurve(intPtr4));
			}

			// Token: 0x06000084 RID: 132 RVA: 0x00003D5C File Offset: 0x00001F5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173902, XrefRangeEnd = 1173904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_startLifetime_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_startLifetime_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000085 RID: 133 RVA: 0x00003DC0 File Offset: 0x00001FC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173904, XrefRangeEnd = 1173906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void get_startSpeed_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_get_startSpeed_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				ret = ((intPtr4 == 0) ? null : new ParticleSystem.MinMaxCurve(intPtr4));
			}

			// Token: 0x06000086 RID: 134 RVA: 0x00003E3C File Offset: 0x0000203C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173906, XrefRangeEnd = 1173908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_startSpeed_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_startSpeed_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000087 RID: 135 RVA: 0x00003EA0 File Offset: 0x000020A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173908, XrefRangeEnd = 1173910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void get_startSize_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxCurve ret)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_get_startSize_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				ret = ((intPtr4 == 0) ? null : new ParticleSystem.MinMaxCurve(intPtr4));
			}

			// Token: 0x06000088 RID: 136 RVA: 0x00003F1C File Offset: 0x0000211C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173910, XrefRangeEnd = 1173912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_startSize_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxCurve value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_startSize_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000089 RID: 137 RVA: 0x00003F80 File Offset: 0x00002180
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173912, XrefRangeEnd = 1173914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void get_startColor_Injected(ref ParticleSystem.MainModule _unity_self, out ParticleSystem.MinMaxGradient ret)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_get_startColor_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxGradient_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				ret = ((intPtr4 == 0) ? null : new ParticleSystem.MinMaxGradient(intPtr4));
			}

			// Token: 0x0600008A RID: 138 RVA: 0x00003FFC File Offset: 0x000021FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173914, XrefRangeEnd = 1173916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_startColor_Injected(ref ParticleSystem.MainModule _unity_self, ref ParticleSystem.MinMaxGradient value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_startColor_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxGradient_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600008B RID: 139 RVA: 0x00004060 File Offset: 0x00002260
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1173885, RefRangeEnd = 1173894, XrefRangeStart = 1173885, XrefRangeEnd = 1173894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_simulationSpeed_Injected(ref ParticleSystem.MainModule _unity_self, float value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_simulationSpeed_Injected_Private_Static_Void_byref_MainModule_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600008C RID: 140 RVA: 0x000040C0 File Offset: 0x000022C0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1173896, RefRangeEnd = 1173897, XrefRangeStart = 1173896, XrefRangeEnd = 1173897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int get_maxParticles_Injected(ref ParticleSystem.MainModule _unity_self)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_get_maxParticles_Injected_Private_Static_Int32_byref_MainModule_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600008D RID: 141 RVA: 0x0000411C File Offset: 0x0000231C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1173899, RefRangeEnd = 1173900, XrefRangeStart = 1173899, XrefRangeEnd = 1173900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_maxParticles_Injected(ref ParticleSystem.MainModule _unity_self, int value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MainModule.NativeMethodInfoPtr_set_maxParticles_Injected_Private_Static_Void_byref_MainModule_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600008E RID: 142 RVA: 0x0000417C File Offset: 0x0000237C
			// Note: this type is marked as 'beforefieldinit'.
			static MainModule()
			{
				Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, "MainModule");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr);
				ParticleSystem.MainModule.NativeFieldInfoPtr_m_ParticleSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, "m_ParticleSystem");
				ParticleSystem.MainModule.NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663326);
				ParticleSystem.MainModule.NativeMethodInfoPtr_get_startLifetime_Public_get_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663327);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_startLifetime_Public_set_Void_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663328);
				ParticleSystem.MainModule.NativeMethodInfoPtr_get_startSpeed_Public_get_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663329);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_startSpeed_Public_set_Void_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663330);
				ParticleSystem.MainModule.NativeMethodInfoPtr_get_startSize_Public_get_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663331);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_startSize_Public_set_Void_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663332);
				ParticleSystem.MainModule.NativeMethodInfoPtr_get_startColor_Public_get_MinMaxGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663333);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_startColor_Public_set_Void_MinMaxGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663334);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_simulationSpeed_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663335);
				ParticleSystem.MainModule.NativeMethodInfoPtr_get_maxParticles_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663336);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_maxParticles_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663337);
				ParticleSystem.MainModule.NativeMethodInfoPtr_get_startLifetime_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663338);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_startLifetime_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663339);
				ParticleSystem.MainModule.NativeMethodInfoPtr_get_startSpeed_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663340);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_startSpeed_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663341);
				ParticleSystem.MainModule.NativeMethodInfoPtr_get_startSize_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663342);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_startSize_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663343);
				ParticleSystem.MainModule.NativeMethodInfoPtr_get_startColor_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663344);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_startColor_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663345);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_simulationSpeed_Injected_Private_Static_Void_byref_MainModule_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663346);
				ParticleSystem.MainModule.NativeMethodInfoPtr_get_maxParticles_Injected_Private_Static_Int32_byref_MainModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663347);
				ParticleSystem.MainModule.NativeMethodInfoPtr_set_maxParticles_Injected_Private_Static_Void_byref_MainModule_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr, 100663348);
			}

			// Token: 0x0600008F RID: 143 RVA: 0x00004387 File Offset: 0x00002587
			public MainModule(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000090 RID: 144 RVA: 0x00004390 File Offset: 0x00002590
			public MainModule()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.MainModule>.NativeClassPtr))
			{
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000091 RID: 145 RVA: 0x000043A4 File Offset: 0x000025A4
			// (set) Token: 0x06000092 RID: 146 RVA: 0x000043D8 File Offset: 0x000025D8
			public unsafe ParticleSystem m_ParticleSystem
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MainModule.NativeFieldInfoPtr_m_ParticleSystem);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MainModule.NativeFieldInfoPtr_m_ParticleSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400003C RID: 60
			private static readonly IntPtr NativeFieldInfoPtr_m_ParticleSystem;

			// Token: 0x0400003D RID: 61
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0;

			// Token: 0x0400003E RID: 62
			private static readonly IntPtr NativeMethodInfoPtr_get_startLifetime_Public_get_MinMaxCurve_0;

			// Token: 0x0400003F RID: 63
			private static readonly IntPtr NativeMethodInfoPtr_set_startLifetime_Public_set_Void_MinMaxCurve_0;

			// Token: 0x04000040 RID: 64
			private static readonly IntPtr NativeMethodInfoPtr_get_startSpeed_Public_get_MinMaxCurve_0;

			// Token: 0x04000041 RID: 65
			private static readonly IntPtr NativeMethodInfoPtr_set_startSpeed_Public_set_Void_MinMaxCurve_0;

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeMethodInfoPtr_get_startSize_Public_get_MinMaxCurve_0;

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeMethodInfoPtr_set_startSize_Public_set_Void_MinMaxCurve_0;

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeMethodInfoPtr_get_startColor_Public_get_MinMaxGradient_0;

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeMethodInfoPtr_set_startColor_Public_set_Void_MinMaxGradient_0;

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeMethodInfoPtr_set_simulationSpeed_Public_set_Void_Single_0;

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeMethodInfoPtr_get_maxParticles_Public_get_Int32_0;

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeMethodInfoPtr_set_maxParticles_Public_set_Void_Int32_0;

			// Token: 0x04000049 RID: 73
			private static readonly IntPtr NativeMethodInfoPtr_get_startLifetime_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0;

			// Token: 0x0400004A RID: 74
			private static readonly IntPtr NativeMethodInfoPtr_set_startLifetime_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0;

			// Token: 0x0400004B RID: 75
			private static readonly IntPtr NativeMethodInfoPtr_get_startSpeed_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0;

			// Token: 0x0400004C RID: 76
			private static readonly IntPtr NativeMethodInfoPtr_set_startSpeed_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0;

			// Token: 0x0400004D RID: 77
			private static readonly IntPtr NativeMethodInfoPtr_get_startSize_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0;

			// Token: 0x0400004E RID: 78
			private static readonly IntPtr NativeMethodInfoPtr_set_startSize_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxCurve_0;

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeMethodInfoPtr_get_startColor_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxGradient_0;

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeMethodInfoPtr_set_startColor_Injected_Private_Static_Void_byref_MainModule_byref_MinMaxGradient_0;

			// Token: 0x04000051 RID: 81
			private static readonly IntPtr NativeMethodInfoPtr_set_simulationSpeed_Injected_Private_Static_Void_byref_MainModule_Single_0;

			// Token: 0x04000052 RID: 82
			private static readonly IntPtr NativeMethodInfoPtr_get_maxParticles_Injected_Private_Static_Int32_byref_MainModule_0;

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeMethodInfoPtr_set_maxParticles_Injected_Private_Static_Void_byref_MainModule_Int32_0;
		}

		// Token: 0x02000004 RID: 4
		public sealed class EmissionModule : ValueType
		{
			// Token: 0x06000093 RID: 147 RVA: 0x00004400 File Offset: 0x00002600
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EmissionModule(ParticleSystem particleSystem)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.EmissionModule>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(particleSystem);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmissionModule.NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x06000094 RID: 148 RVA: 0x00004468 File Offset: 0x00002668
			// (set) Token: 0x06000095 RID: 149 RVA: 0x000044B8 File Offset: 0x000026B8
			public unsafe ParticleSystem.MinMaxCurve rateOverTime
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173918, RefRangeEnd = 1173919, XrefRangeStart = 1173916, XrefRangeEnd = 1173918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmissionModule.NativeMethodInfoPtr_get_rateOverTime_Public_get_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ParticleSystem.MinMaxCurve(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173921, RefRangeEnd = 1173922, XrefRangeStart = 1173919, XrefRangeEnd = 1173921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmissionModule.NativeMethodInfoPtr_set_rateOverTime_Public_set_Void_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000096 RID: 150 RVA: 0x0000451C File Offset: 0x0000271C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173922, XrefRangeEnd = 1173924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void get_rateOverTime_Injected(ref ParticleSystem.EmissionModule _unity_self, out ParticleSystem.MinMaxCurve ret)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmissionModule.NativeMethodInfoPtr_get_rateOverTime_Injected_Private_Static_Void_byref_EmissionModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				ret = ((intPtr4 == 0) ? null : new ParticleSystem.MinMaxCurve(intPtr4));
			}

			// Token: 0x06000097 RID: 151 RVA: 0x00004598 File Offset: 0x00002798
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173924, XrefRangeEnd = 1173926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_rateOverTime_Injected(ref ParticleSystem.EmissionModule _unity_self, ref ParticleSystem.MinMaxCurve value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmissionModule.NativeMethodInfoPtr_set_rateOverTime_Injected_Private_Static_Void_byref_EmissionModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000098 RID: 152 RVA: 0x000045FC File Offset: 0x000027FC
			// Note: this type is marked as 'beforefieldinit'.
			static EmissionModule()
			{
				Il2CppClassPointerStore<ParticleSystem.EmissionModule>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, "EmissionModule");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystem.EmissionModule>.NativeClassPtr);
				ParticleSystem.EmissionModule.NativeFieldInfoPtr_m_ParticleSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmissionModule>.NativeClassPtr, "m_ParticleSystem");
				ParticleSystem.EmissionModule.NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmissionModule>.NativeClassPtr, 100663349);
				ParticleSystem.EmissionModule.NativeMethodInfoPtr_get_rateOverTime_Public_get_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmissionModule>.NativeClassPtr, 100663350);
				ParticleSystem.EmissionModule.NativeMethodInfoPtr_set_rateOverTime_Public_set_Void_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmissionModule>.NativeClassPtr, 100663351);
				ParticleSystem.EmissionModule.NativeMethodInfoPtr_get_rateOverTime_Injected_Private_Static_Void_byref_EmissionModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmissionModule>.NativeClassPtr, 100663352);
				ParticleSystem.EmissionModule.NativeMethodInfoPtr_set_rateOverTime_Injected_Private_Static_Void_byref_EmissionModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmissionModule>.NativeClassPtr, 100663353);
			}

			// Token: 0x06000099 RID: 153 RVA: 0x00004387 File Offset: 0x00002587
			public EmissionModule(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600009A RID: 154 RVA: 0x0000469F File Offset: 0x0000289F
			public EmissionModule()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.EmissionModule>.NativeClassPtr))
			{
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x0600009B RID: 155 RVA: 0x000046B4 File Offset: 0x000028B4
			// (set) Token: 0x0600009C RID: 156 RVA: 0x000046E8 File Offset: 0x000028E8
			public unsafe ParticleSystem m_ParticleSystem
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.EmissionModule.NativeFieldInfoPtr_m_ParticleSystem);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.EmissionModule.NativeFieldInfoPtr_m_ParticleSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeFieldInfoPtr_m_ParticleSystem;

			// Token: 0x04000055 RID: 85
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0;

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeMethodInfoPtr_get_rateOverTime_Public_get_MinMaxCurve_0;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeMethodInfoPtr_set_rateOverTime_Public_set_Void_MinMaxCurve_0;

			// Token: 0x04000058 RID: 88
			private static readonly IntPtr NativeMethodInfoPtr_get_rateOverTime_Injected_Private_Static_Void_byref_EmissionModule_byref_MinMaxCurve_0;

			// Token: 0x04000059 RID: 89
			private static readonly IntPtr NativeMethodInfoPtr_set_rateOverTime_Injected_Private_Static_Void_byref_EmissionModule_byref_MinMaxCurve_0;
		}

		// Token: 0x02000005 RID: 5
		public sealed class ShapeModule : ValueType
		{
			// Token: 0x0600009D RID: 157 RVA: 0x00004710 File Offset: 0x00002910
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShapeModule(ParticleSystem particleSystem)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(particleSystem);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700002B RID: 43
			// (set) Token: 0x0600009E RID: 158 RVA: 0x00004778 File Offset: 0x00002978
			public unsafe ParticleSystemShapeType shapeType
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173928, RefRangeEnd = 1173929, XrefRangeStart = 1173926, XrefRangeEnd = 1173928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_shapeType_Public_set_Void_ParticleSystemShapeType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700002C RID: 44
			// (set) Token: 0x0600009F RID: 159 RVA: 0x000047D4 File Offset: 0x000029D4
			public unsafe float randomDirectionAmount
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173931, RefRangeEnd = 1173932, XrefRangeStart = 1173929, XrefRangeEnd = 1173931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_randomDirectionAmount_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700002D RID: 45
			// (set) Token: 0x060000A0 RID: 160 RVA: 0x00004830 File Offset: 0x00002A30
			public unsafe float radius
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173934, RefRangeEnd = 1173935, XrefRangeStart = 1173932, XrefRangeEnd = 1173934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_radius_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700002E RID: 46
			// (set) Token: 0x060000A1 RID: 161 RVA: 0x0000488C File Offset: 0x00002A8C
			public unsafe float angle
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173937, RefRangeEnd = 1173938, XrefRangeStart = 1173935, XrefRangeEnd = 1173937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_angle_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700002F RID: 47
			// (set) Token: 0x060000A2 RID: 162 RVA: 0x000048E8 File Offset: 0x00002AE8
			public unsafe float length
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173940, RefRangeEnd = 1173941, XrefRangeStart = 1173938, XrefRangeEnd = 1173940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_length_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000030 RID: 48
			// (set) Token: 0x060000A3 RID: 163 RVA: 0x00004944 File Offset: 0x00002B44
			public unsafe float arc
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1173943, RefRangeEnd = 1173944, XrefRangeStart = 1173941, XrefRangeEnd = 1173943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_arc_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060000A4 RID: 164 RVA: 0x000049A0 File Offset: 0x00002BA0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1173928, RefRangeEnd = 1173929, XrefRangeStart = 1173928, XrefRangeEnd = 1173929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_shapeType_Injected(ref ParticleSystem.ShapeModule _unity_self, ParticleSystemShapeType value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_shapeType_Injected_Private_Static_Void_byref_ShapeModule_ParticleSystemShapeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A5 RID: 165 RVA: 0x00004A00 File Offset: 0x00002C00
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1173931, RefRangeEnd = 1173932, XrefRangeStart = 1173931, XrefRangeEnd = 1173932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_randomDirectionAmount_Injected(ref ParticleSystem.ShapeModule _unity_self, float value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_randomDirectionAmount_Injected_Private_Static_Void_byref_ShapeModule_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A6 RID: 166 RVA: 0x00004A60 File Offset: 0x00002C60
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1173934, RefRangeEnd = 1173935, XrefRangeStart = 1173934, XrefRangeEnd = 1173935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_radius_Injected(ref ParticleSystem.ShapeModule _unity_self, float value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_radius_Injected_Private_Static_Void_byref_ShapeModule_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A7 RID: 167 RVA: 0x00004AC0 File Offset: 0x00002CC0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1173937, RefRangeEnd = 1173938, XrefRangeStart = 1173937, XrefRangeEnd = 1173938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_angle_Injected(ref ParticleSystem.ShapeModule _unity_self, float value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_angle_Injected_Private_Static_Void_byref_ShapeModule_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A8 RID: 168 RVA: 0x00004B20 File Offset: 0x00002D20
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1173940, RefRangeEnd = 1173941, XrefRangeStart = 1173940, XrefRangeEnd = 1173941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_length_Injected(ref ParticleSystem.ShapeModule _unity_self, float value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_length_Injected_Private_Static_Void_byref_ShapeModule_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A9 RID: 169 RVA: 0x00004B80 File Offset: 0x00002D80
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1173943, RefRangeEnd = 1173944, XrefRangeStart = 1173943, XrefRangeEnd = 1173944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_arc_Injected(ref ParticleSystem.ShapeModule _unity_self, float value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_arc_Injected_Private_Static_Void_byref_ShapeModule_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000AA RID: 170 RVA: 0x00004BE0 File Offset: 0x00002DE0
			// Note: this type is marked as 'beforefieldinit'.
			static ShapeModule()
			{
				Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, "ShapeModule");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr);
				ParticleSystem.ShapeModule.NativeFieldInfoPtr_m_ParticleSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, "m_ParticleSystem");
				ParticleSystem.ShapeModule.NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663354);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_shapeType_Public_set_Void_ParticleSystemShapeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663355);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_randomDirectionAmount_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663356);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_radius_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663357);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_angle_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663358);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_length_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663359);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_arc_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663360);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_shapeType_Injected_Private_Static_Void_byref_ShapeModule_ParticleSystemShapeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663361);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_randomDirectionAmount_Injected_Private_Static_Void_byref_ShapeModule_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663362);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_radius_Injected_Private_Static_Void_byref_ShapeModule_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663363);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_angle_Injected_Private_Static_Void_byref_ShapeModule_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663364);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_length_Injected_Private_Static_Void_byref_ShapeModule_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663365);
				ParticleSystem.ShapeModule.NativeMethodInfoPtr_set_arc_Injected_Private_Static_Void_byref_ShapeModule_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr, 100663366);
			}

			// Token: 0x060000AB RID: 171 RVA: 0x00004387 File Offset: 0x00002587
			public ShapeModule(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00004D23 File Offset: 0x00002F23
			public ShapeModule()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.ShapeModule>.NativeClassPtr))
			{
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x060000AD RID: 173 RVA: 0x00004D38 File Offset: 0x00002F38
			// (set) Token: 0x060000AE RID: 174 RVA: 0x00004D6C File Offset: 0x00002F6C
			public unsafe ParticleSystem m_ParticleSystem
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.ShapeModule.NativeFieldInfoPtr_m_ParticleSystem);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.ShapeModule.NativeFieldInfoPtr_m_ParticleSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400005A RID: 90
			private static readonly IntPtr NativeFieldInfoPtr_m_ParticleSystem;

			// Token: 0x0400005B RID: 91
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0;

			// Token: 0x0400005C RID: 92
			private static readonly IntPtr NativeMethodInfoPtr_set_shapeType_Public_set_Void_ParticleSystemShapeType_0;

			// Token: 0x0400005D RID: 93
			private static readonly IntPtr NativeMethodInfoPtr_set_randomDirectionAmount_Public_set_Void_Single_0;

			// Token: 0x0400005E RID: 94
			private static readonly IntPtr NativeMethodInfoPtr_set_radius_Public_set_Void_Single_0;

			// Token: 0x0400005F RID: 95
			private static readonly IntPtr NativeMethodInfoPtr_set_angle_Public_set_Void_Single_0;

			// Token: 0x04000060 RID: 96
			private static readonly IntPtr NativeMethodInfoPtr_set_length_Public_set_Void_Single_0;

			// Token: 0x04000061 RID: 97
			private static readonly IntPtr NativeMethodInfoPtr_set_arc_Public_set_Void_Single_0;

			// Token: 0x04000062 RID: 98
			private static readonly IntPtr NativeMethodInfoPtr_set_shapeType_Injected_Private_Static_Void_byref_ShapeModule_ParticleSystemShapeType_0;

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeMethodInfoPtr_set_randomDirectionAmount_Injected_Private_Static_Void_byref_ShapeModule_Single_0;

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeMethodInfoPtr_set_radius_Injected_Private_Static_Void_byref_ShapeModule_Single_0;

			// Token: 0x04000065 RID: 101
			private static readonly IntPtr NativeMethodInfoPtr_set_angle_Injected_Private_Static_Void_byref_ShapeModule_Single_0;

			// Token: 0x04000066 RID: 102
			private static readonly IntPtr NativeMethodInfoPtr_set_length_Injected_Private_Static_Void_byref_ShapeModule_Single_0;

			// Token: 0x04000067 RID: 103
			private static readonly IntPtr NativeMethodInfoPtr_set_arc_Injected_Private_Static_Void_byref_ShapeModule_Single_0;
		}

		// Token: 0x02000006 RID: 6
		[StructLayout(2)]
		public struct Particle
		{
			// Token: 0x17000031 RID: 49
			// (set) Token: 0x060000AF RID: 175 RVA: 0x00004D94 File Offset: 0x00002F94
			public unsafe float lifetime
			{
				[CallerCount(0)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_lifetime_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060000B0 RID: 176 RVA: 0x00004DDC File Offset: 0x00002FDC
			// (set) Token: 0x060000B1 RID: 177 RVA: 0x00004E20 File Offset: 0x00003020
			public unsafe Vector3 position
			{
				[CallerCount(104)]
				[CachedScanResults(RefRangeStart = 758766, RefRangeEnd = 758870, XrefRangeStart = 758766, XrefRangeEnd = 758870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_get_position_Public_get_Vector3_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 758870, RefRangeEnd = 758881, XrefRangeStart = 758870, XrefRangeEnd = 758881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x060000B2 RID: 178 RVA: 0x00004E68 File Offset: 0x00003068
			// (set) Token: 0x060000B3 RID: 179 RVA: 0x00004EAC File Offset: 0x000030AC
			public unsafe Vector3 velocity
			{
				[CallerCount(84)]
				[CachedScanResults(RefRangeStart = 758953, RefRangeEnd = 759037, XrefRangeStart = 758953, XrefRangeEnd = 759037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_get_velocity_Public_get_Vector3_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 759037, RefRangeEnd = 759043, XrefRangeStart = 759037, XrefRangeEnd = 759043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_velocity_Public_set_Void_Vector3_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000B4 RID: 180 RVA: 0x00004EF4 File Offset: 0x000030F4
			// (set) Token: 0x060000B5 RID: 181 RVA: 0x00004F38 File Offset: 0x00003138
			public unsafe float remainingLifetime
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 1173944, RefRangeEnd = 1173956, XrefRangeStart = 1173944, XrefRangeEnd = 1173944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_get_remainingLifetime_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_remainingLifetime_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000B6 RID: 182 RVA: 0x00004F80 File Offset: 0x00003180
			// (set) Token: 0x060000B7 RID: 183 RVA: 0x00004FC4 File Offset: 0x000031C4
			public unsafe float startLifetime
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 1173956, RefRangeEnd = 1173968, XrefRangeStart = 1173956, XrefRangeEnd = 1173956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_get_startLifetime_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_startLifetime_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000036 RID: 54
			// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000500C File Offset: 0x0000320C
			public unsafe Color32 startColor
			{
				[CallerCount(16)]
				[CachedScanResults(RefRangeStart = 54229, RefRangeEnd = 54245, XrefRangeStart = 54229, XrefRangeEnd = 54245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_startColor_Public_set_Void_Color32_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000037 RID: 55
			// (set) Token: 0x060000B9 RID: 185 RVA: 0x00005054 File Offset: 0x00003254
			public unsafe uint randomSeed
			{
				[CallerCount(5)]
				[CachedScanResults(RefRangeStart = 54245, RefRangeEnd = 54250, XrefRangeStart = 54245, XrefRangeEnd = 54250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_randomSeed_Public_set_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000038 RID: 56
			// (set) Token: 0x060000BA RID: 186 RVA: 0x0000509C File Offset: 0x0000329C
			public unsafe float startSize
			{
				[CallerCount(0)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_startSize_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000039 RID: 57
			// (set) Token: 0x060000BB RID: 187 RVA: 0x000050E4 File Offset: 0x000032E4
			public unsafe float rotation
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1173968, RefRangeEnd = 1173971, XrefRangeStart = 1173968, XrefRangeEnd = 1173968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_rotation_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700003A RID: 58
			// (set) Token: 0x060000BC RID: 188 RVA: 0x0000512C File Offset: 0x0000332C
			public unsafe Vector3 rotation3D
			{
				[CallerCount(0)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_rotation3D_Public_set_Void_Vector3_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700003B RID: 59
			// (set) Token: 0x060000BD RID: 189 RVA: 0x00005174 File Offset: 0x00003374
			public unsafe Vector3 angularVelocity3D
			{
				[CallerCount(0)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.Particle.NativeMethodInfoPtr_set_angularVelocity3D_Public_set_Void_Vector3_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060000BE RID: 190 RVA: 0x000051BC File Offset: 0x000033BC
			// Note: this type is marked as 'beforefieldinit'.
			static Particle()
			{
				Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, "Particle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr);
				ParticleSystem.Particle.NativeFieldInfoPtr_m_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_Position");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_Velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_Velocity");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_AnimatedVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_AnimatedVelocity");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_InitialVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_InitialVelocity");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_AxisOfRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_AxisOfRotation");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_Rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_Rotation");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_AngularVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_AngularVelocity");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_StartSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_StartSize");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_StartColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_StartColor");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_RandomSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_RandomSeed");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_ParentRandomSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_ParentRandomSeed");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_Lifetime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_Lifetime");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_StartLifetime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_StartLifetime");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_MeshIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_MeshIndex");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_EmitAccumulator0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_EmitAccumulator0");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_EmitAccumulator1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_EmitAccumulator1");
				ParticleSystem.Particle.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, "m_Flags");
				ParticleSystem.Particle.NativeMethodInfoPtr_set_lifetime_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663367);
				ParticleSystem.Particle.NativeMethodInfoPtr_get_position_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663368);
				ParticleSystem.Particle.NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663369);
				ParticleSystem.Particle.NativeMethodInfoPtr_get_velocity_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663370);
				ParticleSystem.Particle.NativeMethodInfoPtr_set_velocity_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663371);
				ParticleSystem.Particle.NativeMethodInfoPtr_get_remainingLifetime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663372);
				ParticleSystem.Particle.NativeMethodInfoPtr_set_remainingLifetime_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663373);
				ParticleSystem.Particle.NativeMethodInfoPtr_get_startLifetime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663374);
				ParticleSystem.Particle.NativeMethodInfoPtr_set_startLifetime_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663375);
				ParticleSystem.Particle.NativeMethodInfoPtr_set_startColor_Public_set_Void_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663376);
				ParticleSystem.Particle.NativeMethodInfoPtr_set_randomSeed_Public_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663377);
				ParticleSystem.Particle.NativeMethodInfoPtr_set_startSize_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663378);
				ParticleSystem.Particle.NativeMethodInfoPtr_set_rotation_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663379);
				ParticleSystem.Particle.NativeMethodInfoPtr_set_rotation3D_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663380);
				ParticleSystem.Particle.NativeMethodInfoPtr_set_angularVelocity3D_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, 100663381);
			}

			// Token: 0x060000BF RID: 191 RVA: 0x00005467 File Offset: 0x00003667
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ParticleSystem.Particle>.NativeClassPtr, ref this));
			}

			// Token: 0x04000068 RID: 104
			private static readonly IntPtr NativeFieldInfoPtr_m_Position;

			// Token: 0x04000069 RID: 105
			private static readonly IntPtr NativeFieldInfoPtr_m_Velocity;

			// Token: 0x0400006A RID: 106
			private static readonly IntPtr NativeFieldInfoPtr_m_AnimatedVelocity;

			// Token: 0x0400006B RID: 107
			private static readonly IntPtr NativeFieldInfoPtr_m_InitialVelocity;

			// Token: 0x0400006C RID: 108
			private static readonly IntPtr NativeFieldInfoPtr_m_AxisOfRotation;

			// Token: 0x0400006D RID: 109
			private static readonly IntPtr NativeFieldInfoPtr_m_Rotation;

			// Token: 0x0400006E RID: 110
			private static readonly IntPtr NativeFieldInfoPtr_m_AngularVelocity;

			// Token: 0x0400006F RID: 111
			private static readonly IntPtr NativeFieldInfoPtr_m_StartSize;

			// Token: 0x04000070 RID: 112
			private static readonly IntPtr NativeFieldInfoPtr_m_StartColor;

			// Token: 0x04000071 RID: 113
			private static readonly IntPtr NativeFieldInfoPtr_m_RandomSeed;

			// Token: 0x04000072 RID: 114
			private static readonly IntPtr NativeFieldInfoPtr_m_ParentRandomSeed;

			// Token: 0x04000073 RID: 115
			private static readonly IntPtr NativeFieldInfoPtr_m_Lifetime;

			// Token: 0x04000074 RID: 116
			private static readonly IntPtr NativeFieldInfoPtr_m_StartLifetime;

			// Token: 0x04000075 RID: 117
			private static readonly IntPtr NativeFieldInfoPtr_m_MeshIndex;

			// Token: 0x04000076 RID: 118
			private static readonly IntPtr NativeFieldInfoPtr_m_EmitAccumulator0;

			// Token: 0x04000077 RID: 119
			private static readonly IntPtr NativeFieldInfoPtr_m_EmitAccumulator1;

			// Token: 0x04000078 RID: 120
			private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

			// Token: 0x04000079 RID: 121
			private static readonly IntPtr NativeMethodInfoPtr_set_lifetime_Public_set_Void_Single_0;

			// Token: 0x0400007A RID: 122
			private static readonly IntPtr NativeMethodInfoPtr_get_position_Public_get_Vector3_0;

			// Token: 0x0400007B RID: 123
			private static readonly IntPtr NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0;

			// Token: 0x0400007C RID: 124
			private static readonly IntPtr NativeMethodInfoPtr_get_velocity_Public_get_Vector3_0;

			// Token: 0x0400007D RID: 125
			private static readonly IntPtr NativeMethodInfoPtr_set_velocity_Public_set_Void_Vector3_0;

			// Token: 0x0400007E RID: 126
			private static readonly IntPtr NativeMethodInfoPtr_get_remainingLifetime_Public_get_Single_0;

			// Token: 0x0400007F RID: 127
			private static readonly IntPtr NativeMethodInfoPtr_set_remainingLifetime_Public_set_Void_Single_0;

			// Token: 0x04000080 RID: 128
			private static readonly IntPtr NativeMethodInfoPtr_get_startLifetime_Public_get_Single_0;

			// Token: 0x04000081 RID: 129
			private static readonly IntPtr NativeMethodInfoPtr_set_startLifetime_Public_set_Void_Single_0;

			// Token: 0x04000082 RID: 130
			private static readonly IntPtr NativeMethodInfoPtr_set_startColor_Public_set_Void_Color32_0;

			// Token: 0x04000083 RID: 131
			private static readonly IntPtr NativeMethodInfoPtr_set_randomSeed_Public_set_Void_UInt32_0;

			// Token: 0x04000084 RID: 132
			private static readonly IntPtr NativeMethodInfoPtr_set_startSize_Public_set_Void_Single_0;

			// Token: 0x04000085 RID: 133
			private static readonly IntPtr NativeMethodInfoPtr_set_rotation_Public_set_Void_Single_0;

			// Token: 0x04000086 RID: 134
			private static readonly IntPtr NativeMethodInfoPtr_set_rotation3D_Public_set_Void_Vector3_0;

			// Token: 0x04000087 RID: 135
			private static readonly IntPtr NativeMethodInfoPtr_set_angularVelocity3D_Public_set_Void_Vector3_0;

			// Token: 0x04000088 RID: 136
			[FieldOffset(0)]
			public Vector3 m_Position;

			// Token: 0x04000089 RID: 137
			[FieldOffset(12)]
			public Vector3 m_Velocity;

			// Token: 0x0400008A RID: 138
			[FieldOffset(24)]
			public Vector3 m_AnimatedVelocity;

			// Token: 0x0400008B RID: 139
			[FieldOffset(36)]
			public Vector3 m_InitialVelocity;

			// Token: 0x0400008C RID: 140
			[FieldOffset(48)]
			public Vector3 m_AxisOfRotation;

			// Token: 0x0400008D RID: 141
			[FieldOffset(60)]
			public Vector3 m_Rotation;

			// Token: 0x0400008E RID: 142
			[FieldOffset(72)]
			public Vector3 m_AngularVelocity;

			// Token: 0x0400008F RID: 143
			[FieldOffset(84)]
			public Vector3 m_StartSize;

			// Token: 0x04000090 RID: 144
			[FieldOffset(96)]
			public Color32 m_StartColor;

			// Token: 0x04000091 RID: 145
			[FieldOffset(100)]
			public uint m_RandomSeed;

			// Token: 0x04000092 RID: 146
			[FieldOffset(104)]
			public uint m_ParentRandomSeed;

			// Token: 0x04000093 RID: 147
			[FieldOffset(108)]
			public float m_Lifetime;

			// Token: 0x04000094 RID: 148
			[FieldOffset(112)]
			public float m_StartLifetime;

			// Token: 0x04000095 RID: 149
			[FieldOffset(116)]
			public int m_MeshIndex;

			// Token: 0x04000096 RID: 150
			[FieldOffset(120)]
			public float m_EmitAccumulator0;

			// Token: 0x04000097 RID: 151
			[FieldOffset(124)]
			public float m_EmitAccumulator1;

			// Token: 0x04000098 RID: 152
			[FieldOffset(128)]
			public uint m_Flags;

			// Token: 0x02000007 RID: 7
			public enum Flags
			{
				// Token: 0x0400009A RID: 154
				Size3D = 1,
				// Token: 0x0400009B RID: 155
				Rotation3D,
				// Token: 0x0400009C RID: 156
				MeshIndex = 4
			}
		}

		// Token: 0x02000008 RID: 8
		[Serializable]
		public sealed class MinMaxCurve : ValueType
		{
			// Token: 0x060000C0 RID: 192 RVA: 0x0000547C File Offset: 0x0000367C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173971, XrefRangeEnd = 1173973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MinMaxCurve(float constant)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref constant;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxCurve.NativeMethodInfoPtr__ctor_Public_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000042 RID: 66
			// (set) Token: 0x060000C1 RID: 193 RVA: 0x000054E0 File Offset: 0x000036E0
			public unsafe ParticleSystemCurveMode mode
			{
				[CallerCount(18)]
				[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxCurve.NativeMethodInfoPtr_set_mode_Public_set_Void_ParticleSystemCurveMode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000043 RID: 67
			// (set) Token: 0x060000C2 RID: 194 RVA: 0x0000553C File Offset: 0x0000373C
			public unsafe float constantMax
			{
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 936963, RefRangeEnd = 936970, XrefRangeStart = 936963, XrefRangeEnd = 936970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxCurve.NativeMethodInfoPtr_set_constantMax_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000044 RID: 68
			// (set) Token: 0x060000C3 RID: 195 RVA: 0x00005598 File Offset: 0x00003798
			public unsafe float constantMin
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 936961, RefRangeEnd = 936963, XrefRangeStart = 936961, XrefRangeEnd = 936963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxCurve.NativeMethodInfoPtr_set_constantMin_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000045 RID: 69
			// (set) Token: 0x060000C4 RID: 196 RVA: 0x000055F4 File Offset: 0x000037F4
			public unsafe float constant
			{
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 936963, RefRangeEnd = 936970, XrefRangeStart = 936963, XrefRangeEnd = 936970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxCurve.NativeMethodInfoPtr_set_constant_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060000C5 RID: 197 RVA: 0x00005650 File Offset: 0x00003850
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1173975, RefRangeEnd = 1173990, XrefRangeStart = 1173973, XrefRangeEnd = 1173975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public new unsafe static implicit operator ParticleSystem.MinMaxCurve(float constant)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref constant;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxCurve.NativeMethodInfoPtr_op_Implicit_Public_Static_MinMaxCurve_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ParticleSystem.MinMaxCurve(intPtr);
				}
			}

			// Token: 0x060000C6 RID: 198 RVA: 0x000056A0 File Offset: 0x000038A0
			// Note: this type is marked as 'beforefieldinit'.
			static MinMaxCurve()
			{
				Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, "MinMaxCurve");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr);
				ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_Mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, "m_Mode");
				ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_CurveMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, "m_CurveMultiplier");
				ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_CurveMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, "m_CurveMin");
				ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_CurveMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, "m_CurveMax");
				ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_ConstantMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, "m_ConstantMin");
				ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_ConstantMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, "m_ConstantMax");
				ParticleSystem.MinMaxCurve.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, 100663382);
				ParticleSystem.MinMaxCurve.NativeMethodInfoPtr_set_mode_Public_set_Void_ParticleSystemCurveMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, 100663383);
				ParticleSystem.MinMaxCurve.NativeMethodInfoPtr_set_constantMax_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, 100663384);
				ParticleSystem.MinMaxCurve.NativeMethodInfoPtr_set_constantMin_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, 100663385);
				ParticleSystem.MinMaxCurve.NativeMethodInfoPtr_set_constant_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, 100663386);
				ParticleSystem.MinMaxCurve.NativeMethodInfoPtr_op_Implicit_Public_Static_MinMaxCurve_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr, 100663387);
			}

			// Token: 0x060000C7 RID: 199 RVA: 0x00004387 File Offset: 0x00002587
			public MinMaxCurve(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000C8 RID: 200 RVA: 0x000057BB File Offset: 0x000039BB
			public MinMaxCurve()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.MinMaxCurve>.NativeClassPtr))
			{
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x060000C9 RID: 201 RVA: 0x000057D0 File Offset: 0x000039D0
			// (set) Token: 0x060000CA RID: 202 RVA: 0x000057F8 File Offset: 0x000039F8
			public unsafe ParticleSystemCurveMode m_Mode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_Mode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_Mode)) = value;
				}
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x060000CB RID: 203 RVA: 0x0000581C File Offset: 0x00003A1C
			// (set) Token: 0x060000CC RID: 204 RVA: 0x00005844 File Offset: 0x00003A44
			public unsafe float m_CurveMultiplier
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_CurveMultiplier);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_CurveMultiplier)) = value;
				}
			}

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x060000CD RID: 205 RVA: 0x00005868 File Offset: 0x00003A68
			// (set) Token: 0x060000CE RID: 206 RVA: 0x0000589C File Offset: 0x00003A9C
			public unsafe AnimationCurve m_CurveMin
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_CurveMin);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_CurveMin), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x060000CF RID: 207 RVA: 0x000058C4 File Offset: 0x00003AC4
			// (set) Token: 0x060000D0 RID: 208 RVA: 0x000058F8 File Offset: 0x00003AF8
			public unsafe AnimationCurve m_CurveMax
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_CurveMax);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_CurveMax), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005920 File Offset: 0x00003B20
			// (set) Token: 0x060000D2 RID: 210 RVA: 0x00005948 File Offset: 0x00003B48
			public unsafe float m_ConstantMin
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_ConstantMin);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_ConstantMin)) = value;
				}
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000596C File Offset: 0x00003B6C
			// (set) Token: 0x060000D4 RID: 212 RVA: 0x00005994 File Offset: 0x00003B94
			public unsafe float m_ConstantMax
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_ConstantMax);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxCurve.NativeFieldInfoPtr_m_ConstantMax)) = value;
				}
			}

			// Token: 0x0400009D RID: 157
			private static readonly IntPtr NativeFieldInfoPtr_m_Mode;

			// Token: 0x0400009E RID: 158
			private static readonly IntPtr NativeFieldInfoPtr_m_CurveMultiplier;

			// Token: 0x0400009F RID: 159
			private static readonly IntPtr NativeFieldInfoPtr_m_CurveMin;

			// Token: 0x040000A0 RID: 160
			private static readonly IntPtr NativeFieldInfoPtr_m_CurveMax;

			// Token: 0x040000A1 RID: 161
			private static readonly IntPtr NativeFieldInfoPtr_m_ConstantMin;

			// Token: 0x040000A2 RID: 162
			private static readonly IntPtr NativeFieldInfoPtr_m_ConstantMax;

			// Token: 0x040000A3 RID: 163
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;

			// Token: 0x040000A4 RID: 164
			private static readonly IntPtr NativeMethodInfoPtr_set_mode_Public_set_Void_ParticleSystemCurveMode_0;

			// Token: 0x040000A5 RID: 165
			private static readonly IntPtr NativeMethodInfoPtr_set_constantMax_Public_set_Void_Single_0;

			// Token: 0x040000A6 RID: 166
			private static readonly IntPtr NativeMethodInfoPtr_set_constantMin_Public_set_Void_Single_0;

			// Token: 0x040000A7 RID: 167
			private static readonly IntPtr NativeMethodInfoPtr_set_constant_Public_set_Void_Single_0;

			// Token: 0x040000A8 RID: 168
			private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MinMaxCurve_Single_0;
		}

		// Token: 0x02000009 RID: 9
		[Serializable]
		public sealed class MinMaxGradient : ValueType
		{
			// Token: 0x060000D5 RID: 213 RVA: 0x000059B8 File Offset: 0x00003BB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173990, XrefRangeEnd = 1173992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MinMaxGradient(Color color)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref color;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000D6 RID: 214 RVA: 0x00005A1C File Offset: 0x00003C1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173992, XrefRangeEnd = 1173994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MinMaxGradient(Gradient gradient)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(gradient);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxGradient.NativeMethodInfoPtr__ctor_Public_Void_Gradient_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700004B RID: 75
			// (set) Token: 0x060000D7 RID: 215 RVA: 0x00005A84 File Offset: 0x00003C84
			public unsafe ParticleSystemGradientMode mode
			{
				[CallerCount(18)]
				[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxGradient.NativeMethodInfoPtr_set_mode_Public_set_Void_ParticleSystemGradientMode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700004C RID: 76
			// (set) Token: 0x060000D8 RID: 216 RVA: 0x00005AE0 File Offset: 0x00003CE0
			public unsafe Color color
			{
				[CallerCount(5)]
				[CachedScanResults(RefRangeStart = 722833, RefRangeEnd = 722838, XrefRangeStart = 722833, XrefRangeEnd = 722838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxGradient.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700004D RID: 77
			// (set) Token: 0x060000D9 RID: 217 RVA: 0x00005B3C File Offset: 0x00003D3C
			public unsafe Gradient gradient
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxGradient.NativeMethodInfoPtr_set_gradient_Public_set_Void_Gradient_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060000DA RID: 218 RVA: 0x00005B9C File Offset: 0x00003D9C
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1173996, RefRangeEnd = 1174006, XrefRangeStart = 1173994, XrefRangeEnd = 1173996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static implicit operator ParticleSystem.MinMaxGradient(Color color)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref color;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxGradient.NativeMethodInfoPtr_op_Implicit_Public_Static_MinMaxGradient_Color_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ParticleSystem.MinMaxGradient(intPtr);
				}
			}

			// Token: 0x060000DB RID: 219 RVA: 0x00005BEC File Offset: 0x00003DEC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1174008, RefRangeEnd = 1174009, XrefRangeStart = 1174006, XrefRangeEnd = 1174008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static implicit operator ParticleSystem.MinMaxGradient(Gradient gradient)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(gradient);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.MinMaxGradient.NativeMethodInfoPtr_op_Implicit_Public_Static_MinMaxGradient_Gradient_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ParticleSystem.MinMaxGradient(intPtr);
				}
			}

			// Token: 0x060000DC RID: 220 RVA: 0x00005C40 File Offset: 0x00003E40
			// Note: this type is marked as 'beforefieldinit'.
			static MinMaxGradient()
			{
				Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, "MinMaxGradient");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr);
				ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_Mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, "m_Mode");
				ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_GradientMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, "m_GradientMin");
				ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_GradientMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, "m_GradientMax");
				ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_ColorMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, "m_ColorMin");
				ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_ColorMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, "m_ColorMax");
				ParticleSystem.MinMaxGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, 100663388);
				ParticleSystem.MinMaxGradient.NativeMethodInfoPtr__ctor_Public_Void_Gradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, 100663389);
				ParticleSystem.MinMaxGradient.NativeMethodInfoPtr_set_mode_Public_set_Void_ParticleSystemGradientMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, 100663390);
				ParticleSystem.MinMaxGradient.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, 100663391);
				ParticleSystem.MinMaxGradient.NativeMethodInfoPtr_set_gradient_Public_set_Void_Gradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, 100663392);
				ParticleSystem.MinMaxGradient.NativeMethodInfoPtr_op_Implicit_Public_Static_MinMaxGradient_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, 100663393);
				ParticleSystem.MinMaxGradient.NativeMethodInfoPtr_op_Implicit_Public_Static_MinMaxGradient_Gradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr, 100663394);
			}

			// Token: 0x060000DD RID: 221 RVA: 0x00004387 File Offset: 0x00002587
			public MinMaxGradient(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000DE RID: 222 RVA: 0x00005D5B File Offset: 0x00003F5B
			public MinMaxGradient()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.MinMaxGradient>.NativeClassPtr))
			{
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x060000DF RID: 223 RVA: 0x00005D70 File Offset: 0x00003F70
			// (set) Token: 0x060000E0 RID: 224 RVA: 0x00005D98 File Offset: 0x00003F98
			public unsafe ParticleSystemGradientMode m_Mode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_Mode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_Mode)) = value;
				}
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x060000E1 RID: 225 RVA: 0x00005DBC File Offset: 0x00003FBC
			// (set) Token: 0x060000E2 RID: 226 RVA: 0x00005DF0 File Offset: 0x00003FF0
			public unsafe Gradient m_GradientMin
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_GradientMin);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gradient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_GradientMin), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x060000E3 RID: 227 RVA: 0x00005E18 File Offset: 0x00004018
			// (set) Token: 0x060000E4 RID: 228 RVA: 0x00005E4C File Offset: 0x0000404C
			public unsafe Gradient m_GradientMax
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_GradientMax);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gradient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_GradientMax), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x060000E5 RID: 229 RVA: 0x00005E74 File Offset: 0x00004074
			// (set) Token: 0x060000E6 RID: 230 RVA: 0x00005E9C File Offset: 0x0000409C
			public unsafe Color m_ColorMin
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_ColorMin);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_ColorMin)) = value;
				}
			}

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x060000E7 RID: 231 RVA: 0x00005EC0 File Offset: 0x000040C0
			// (set) Token: 0x060000E8 RID: 232 RVA: 0x00005EE8 File Offset: 0x000040E8
			public unsafe Color m_ColorMax
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_ColorMax);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.MinMaxGradient.NativeFieldInfoPtr_m_ColorMax)) = value;
				}
			}

			// Token: 0x040000A9 RID: 169
			private static readonly IntPtr NativeFieldInfoPtr_m_Mode;

			// Token: 0x040000AA RID: 170
			private static readonly IntPtr NativeFieldInfoPtr_m_GradientMin;

			// Token: 0x040000AB RID: 171
			private static readonly IntPtr NativeFieldInfoPtr_m_GradientMax;

			// Token: 0x040000AC RID: 172
			private static readonly IntPtr NativeFieldInfoPtr_m_ColorMin;

			// Token: 0x040000AD RID: 173
			private static readonly IntPtr NativeFieldInfoPtr_m_ColorMax;

			// Token: 0x040000AE RID: 174
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_0;

			// Token: 0x040000AF RID: 175
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Gradient_0;

			// Token: 0x040000B0 RID: 176
			private static readonly IntPtr NativeMethodInfoPtr_set_mode_Public_set_Void_ParticleSystemGradientMode_0;

			// Token: 0x040000B1 RID: 177
			private static readonly IntPtr NativeMethodInfoPtr_set_color_Public_set_Void_Color_0;

			// Token: 0x040000B2 RID: 178
			private static readonly IntPtr NativeMethodInfoPtr_set_gradient_Public_set_Void_Gradient_0;

			// Token: 0x040000B3 RID: 179
			private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MinMaxGradient_Color_0;

			// Token: 0x040000B4 RID: 180
			private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_MinMaxGradient_Gradient_0;
		}

		// Token: 0x0200000A RID: 10
		[StructLayout(2)]
		public struct EmitParams
		{
			// Token: 0x1700004E RID: 78
			// (set) Token: 0x060000E9 RID: 233 RVA: 0x00005F0C File Offset: 0x0000410C
			public unsafe Vector3 position
			{
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 1174009, RefRangeEnd = 1174016, XrefRangeStart = 1174009, XrefRangeEnd = 1174009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmitParams.NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700004F RID: 79
			// (set) Token: 0x060000EA RID: 234 RVA: 0x00005F54 File Offset: 0x00004154
			public unsafe bool applyShapeToPosition
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1174016, RefRangeEnd = 1174019, XrefRangeStart = 1174016, XrefRangeEnd = 1174016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmitParams.NativeMethodInfoPtr_set_applyShapeToPosition_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000050 RID: 80
			// (set) Token: 0x060000EB RID: 235 RVA: 0x00005F9C File Offset: 0x0000419C
			public unsafe Vector3 velocity
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 1174019, RefRangeEnd = 1174027, XrefRangeStart = 1174019, XrefRangeEnd = 1174019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmitParams.NativeMethodInfoPtr_set_velocity_Public_set_Void_Vector3_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000051 RID: 81
			// (set) Token: 0x060000EC RID: 236 RVA: 0x00005FE4 File Offset: 0x000041E4
			public unsafe float startLifetime
			{
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 1174027, RefRangeEnd = 1174033, XrefRangeStart = 1174027, XrefRangeEnd = 1174027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmitParams.NativeMethodInfoPtr_set_startLifetime_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000052 RID: 82
			// (set) Token: 0x060000ED RID: 237 RVA: 0x0000602C File Offset: 0x0000422C
			public unsafe float startSize
			{
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 1174033, RefRangeEnd = 1174040, XrefRangeStart = 1174033, XrefRangeEnd = 1174033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmitParams.NativeMethodInfoPtr_set_startSize_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000053 RID: 83
			// (set) Token: 0x060000EE RID: 238 RVA: 0x00006074 File Offset: 0x00004274
			public unsafe float rotation
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 1174040, RefRangeEnd = 1174048, XrefRangeStart = 1174040, XrefRangeEnd = 1174040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmitParams.NativeMethodInfoPtr_set_rotation_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000054 RID: 84
			// (set) Token: 0x060000EF RID: 239 RVA: 0x000060BC File Offset: 0x000042BC
			public unsafe Color32 startColor
			{
				[CallerCount(9)]
				[CachedScanResults(RefRangeStart = 1174048, RefRangeEnd = 1174057, XrefRangeStart = 1174048, XrefRangeEnd = 1174048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.EmitParams.NativeMethodInfoPtr_set_startColor_Public_set_Void_Color32_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060000F0 RID: 240 RVA: 0x00006104 File Offset: 0x00004304
			// Note: this type is marked as 'beforefieldinit'.
			static EmitParams()
			{
				Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, "EmitParams");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr);
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_Particle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_Particle");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_PositionSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_PositionSet");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_VelocitySet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_VelocitySet");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_AxisOfRotationSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_AxisOfRotationSet");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_RotationSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_RotationSet");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_AngularVelocitySet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_AngularVelocitySet");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_StartSizeSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_StartSizeSet");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_StartColorSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_StartColorSet");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_RandomSeedSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_RandomSeedSet");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_StartLifetimeSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_StartLifetimeSet");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_MeshIndexSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_MeshIndexSet");
				ParticleSystem.EmitParams.NativeFieldInfoPtr_m_ApplyShapeToPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, "m_ApplyShapeToPosition");
				ParticleSystem.EmitParams.NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, 100663395);
				ParticleSystem.EmitParams.NativeMethodInfoPtr_set_applyShapeToPosition_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, 100663396);
				ParticleSystem.EmitParams.NativeMethodInfoPtr_set_velocity_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, 100663397);
				ParticleSystem.EmitParams.NativeMethodInfoPtr_set_startLifetime_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, 100663398);
				ParticleSystem.EmitParams.NativeMethodInfoPtr_set_startSize_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, 100663399);
				ParticleSystem.EmitParams.NativeMethodInfoPtr_set_rotation_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, 100663400);
				ParticleSystem.EmitParams.NativeMethodInfoPtr_set_startColor_Public_set_Void_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, 100663401);
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x000062AB File Offset: 0x000044AB
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ParticleSystem.EmitParams>.NativeClassPtr, ref this));
			}

			// Token: 0x040000B5 RID: 181
			private static readonly IntPtr NativeFieldInfoPtr_m_Particle;

			// Token: 0x040000B6 RID: 182
			private static readonly IntPtr NativeFieldInfoPtr_m_PositionSet;

			// Token: 0x040000B7 RID: 183
			private static readonly IntPtr NativeFieldInfoPtr_m_VelocitySet;

			// Token: 0x040000B8 RID: 184
			private static readonly IntPtr NativeFieldInfoPtr_m_AxisOfRotationSet;

			// Token: 0x040000B9 RID: 185
			private static readonly IntPtr NativeFieldInfoPtr_m_RotationSet;

			// Token: 0x040000BA RID: 186
			private static readonly IntPtr NativeFieldInfoPtr_m_AngularVelocitySet;

			// Token: 0x040000BB RID: 187
			private static readonly IntPtr NativeFieldInfoPtr_m_StartSizeSet;

			// Token: 0x040000BC RID: 188
			private static readonly IntPtr NativeFieldInfoPtr_m_StartColorSet;

			// Token: 0x040000BD RID: 189
			private static readonly IntPtr NativeFieldInfoPtr_m_RandomSeedSet;

			// Token: 0x040000BE RID: 190
			private static readonly IntPtr NativeFieldInfoPtr_m_StartLifetimeSet;

			// Token: 0x040000BF RID: 191
			private static readonly IntPtr NativeFieldInfoPtr_m_MeshIndexSet;

			// Token: 0x040000C0 RID: 192
			private static readonly IntPtr NativeFieldInfoPtr_m_ApplyShapeToPosition;

			// Token: 0x040000C1 RID: 193
			private static readonly IntPtr NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0;

			// Token: 0x040000C2 RID: 194
			private static readonly IntPtr NativeMethodInfoPtr_set_applyShapeToPosition_Public_set_Void_Boolean_0;

			// Token: 0x040000C3 RID: 195
			private static readonly IntPtr NativeMethodInfoPtr_set_velocity_Public_set_Void_Vector3_0;

			// Token: 0x040000C4 RID: 196
			private static readonly IntPtr NativeMethodInfoPtr_set_startLifetime_Public_set_Void_Single_0;

			// Token: 0x040000C5 RID: 197
			private static readonly IntPtr NativeMethodInfoPtr_set_startSize_Public_set_Void_Single_0;

			// Token: 0x040000C6 RID: 198
			private static readonly IntPtr NativeMethodInfoPtr_set_rotation_Public_set_Void_Single_0;

			// Token: 0x040000C7 RID: 199
			private static readonly IntPtr NativeMethodInfoPtr_set_startColor_Public_set_Void_Color32_0;

			// Token: 0x040000C8 RID: 200
			[FieldOffset(0)]
			public ParticleSystem.Particle m_Particle;

			// Token: 0x040000C9 RID: 201
			[FieldOffset(132)]
			[MarshalAs(4)]
			public bool m_PositionSet;

			// Token: 0x040000CA RID: 202
			[FieldOffset(133)]
			[MarshalAs(4)]
			public bool m_VelocitySet;

			// Token: 0x040000CB RID: 203
			[FieldOffset(134)]
			[MarshalAs(4)]
			public bool m_AxisOfRotationSet;

			// Token: 0x040000CC RID: 204
			[FieldOffset(135)]
			[MarshalAs(4)]
			public bool m_RotationSet;

			// Token: 0x040000CD RID: 205
			[FieldOffset(136)]
			[MarshalAs(4)]
			public bool m_AngularVelocitySet;

			// Token: 0x040000CE RID: 206
			[FieldOffset(137)]
			[MarshalAs(4)]
			public bool m_StartSizeSet;

			// Token: 0x040000CF RID: 207
			[FieldOffset(138)]
			[MarshalAs(4)]
			public bool m_StartColorSet;

			// Token: 0x040000D0 RID: 208
			[FieldOffset(139)]
			[MarshalAs(4)]
			public bool m_RandomSeedSet;

			// Token: 0x040000D1 RID: 209
			[FieldOffset(140)]
			[MarshalAs(4)]
			public bool m_StartLifetimeSet;

			// Token: 0x040000D2 RID: 210
			[FieldOffset(141)]
			[MarshalAs(4)]
			public bool m_MeshIndexSet;

			// Token: 0x040000D3 RID: 211
			[FieldOffset(142)]
			[MarshalAs(4)]
			public bool m_ApplyShapeToPosition;
		}

		// Token: 0x0200000B RID: 11
		public sealed class ColorOverLifetimeModule : ValueType
		{
			// Token: 0x060000F2 RID: 242 RVA: 0x000062C0 File Offset: 0x000044C0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ColorOverLifetimeModule(ParticleSystem particleSystem)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.ColorOverLifetimeModule>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(particleSystem);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ColorOverLifetimeModule.NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000056 RID: 86
			// (set) Token: 0x060000F3 RID: 243 RVA: 0x00006328 File Offset: 0x00004528
			public unsafe ParticleSystem.MinMaxGradient color
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1174059, RefRangeEnd = 1174060, XrefRangeStart = 1174057, XrefRangeEnd = 1174059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ColorOverLifetimeModule.NativeMethodInfoPtr_set_color_Public_set_Void_MinMaxGradient_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060000F4 RID: 244 RVA: 0x0000638C File Offset: 0x0000458C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174060, XrefRangeEnd = 1174062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_color_Injected(ref ParticleSystem.ColorOverLifetimeModule _unity_self, ref ParticleSystem.MinMaxGradient value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.ColorOverLifetimeModule.NativeMethodInfoPtr_set_color_Injected_Private_Static_Void_byref_ColorOverLifetimeModule_byref_MinMaxGradient_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000F5 RID: 245 RVA: 0x000063F0 File Offset: 0x000045F0
			// Note: this type is marked as 'beforefieldinit'.
			static ColorOverLifetimeModule()
			{
				Il2CppClassPointerStore<ParticleSystem.ColorOverLifetimeModule>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, "ColorOverLifetimeModule");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystem.ColorOverLifetimeModule>.NativeClassPtr);
				ParticleSystem.ColorOverLifetimeModule.NativeFieldInfoPtr_m_ParticleSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.ColorOverLifetimeModule>.NativeClassPtr, "m_ParticleSystem");
				ParticleSystem.ColorOverLifetimeModule.NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ColorOverLifetimeModule>.NativeClassPtr, 100663402);
				ParticleSystem.ColorOverLifetimeModule.NativeMethodInfoPtr_set_color_Public_set_Void_MinMaxGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ColorOverLifetimeModule>.NativeClassPtr, 100663403);
				ParticleSystem.ColorOverLifetimeModule.NativeMethodInfoPtr_set_color_Injected_Private_Static_Void_byref_ColorOverLifetimeModule_byref_MinMaxGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.ColorOverLifetimeModule>.NativeClassPtr, 100663404);
			}

			// Token: 0x060000F6 RID: 246 RVA: 0x00004387 File Offset: 0x00002587
			public ColorOverLifetimeModule(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000F7 RID: 247 RVA: 0x0000646B File Offset: 0x0000466B
			public ColorOverLifetimeModule()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.ColorOverLifetimeModule>.NativeClassPtr))
			{
			}

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060000F8 RID: 248 RVA: 0x00006480 File Offset: 0x00004680
			// (set) Token: 0x060000F9 RID: 249 RVA: 0x000064B4 File Offset: 0x000046B4
			public unsafe ParticleSystem m_ParticleSystem
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.ColorOverLifetimeModule.NativeFieldInfoPtr_m_ParticleSystem);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.ColorOverLifetimeModule.NativeFieldInfoPtr_m_ParticleSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeFieldInfoPtr_m_ParticleSystem;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeMethodInfoPtr_set_color_Public_set_Void_MinMaxGradient_0;

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeMethodInfoPtr_set_color_Injected_Private_Static_Void_byref_ColorOverLifetimeModule_byref_MinMaxGradient_0;
		}

		// Token: 0x0200000C RID: 12
		public sealed class NoiseModule : ValueType
		{
			// Token: 0x060000FA RID: 250 RVA: 0x000064DC File Offset: 0x000046DC
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NoiseModule(ParticleSystem particleSystem)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(particleSystem);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000058 RID: 88
			// (set) Token: 0x060000FB RID: 251 RVA: 0x00006544 File Offset: 0x00004744
			public unsafe ParticleSystem.MinMaxCurve strength
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1174064, RefRangeEnd = 1174067, XrefRangeStart = 1174062, XrefRangeEnd = 1174064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strength_Public_set_Void_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000059 RID: 89
			// (set) Token: 0x060000FC RID: 252 RVA: 0x000065A8 File Offset: 0x000047A8
			public unsafe ParticleSystem.MinMaxCurve strengthX
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1174069, RefRangeEnd = 1174072, XrefRangeStart = 1174067, XrefRangeEnd = 1174069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthX_Public_set_Void_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700005A RID: 90
			// (set) Token: 0x060000FD RID: 253 RVA: 0x0000660C File Offset: 0x0000480C
			public unsafe ParticleSystem.MinMaxCurve strengthY
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1174074, RefRangeEnd = 1174077, XrefRangeStart = 1174072, XrefRangeEnd = 1174074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthY_Public_set_Void_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700005B RID: 91
			// (set) Token: 0x060000FE RID: 254 RVA: 0x00006670 File Offset: 0x00004870
			public unsafe ParticleSystem.MinMaxCurve strengthZ
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1174079, RefRangeEnd = 1174082, XrefRangeStart = 1174077, XrefRangeEnd = 1174079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthZ_Public_set_Void_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700005C RID: 92
			// (set) Token: 0x060000FF RID: 255 RVA: 0x000066D4 File Offset: 0x000048D4
			public unsafe float frequency
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1174084, RefRangeEnd = 1174087, XrefRangeStart = 1174082, XrefRangeEnd = 1174084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_frequency_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700005D RID: 93
			// (set) Token: 0x06000100 RID: 256 RVA: 0x00006730 File Offset: 0x00004930
			public unsafe int octaveCount
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1174089, RefRangeEnd = 1174092, XrefRangeStart = 1174087, XrefRangeEnd = 1174089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveCount_Public_set_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700005E RID: 94
			// (set) Token: 0x06000101 RID: 257 RVA: 0x0000678C File Offset: 0x0000498C
			public unsafe float octaveMultiplier
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1174094, RefRangeEnd = 1174097, XrefRangeStart = 1174092, XrefRangeEnd = 1174094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveMultiplier_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700005F RID: 95
			// (set) Token: 0x06000102 RID: 258 RVA: 0x000067E8 File Offset: 0x000049E8
			public unsafe float octaveScale
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1174099, RefRangeEnd = 1174102, XrefRangeStart = 1174097, XrefRangeEnd = 1174099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveScale_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000060 RID: 96
			// (set) Token: 0x06000103 RID: 259 RVA: 0x00006844 File Offset: 0x00004A44
			public unsafe ParticleSystem.MinMaxCurve scrollSpeed
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 1174104, RefRangeEnd = 1174107, XrefRangeStart = 1174102, XrefRangeEnd = 1174104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_scrollSpeed_Public_set_Void_MinMaxCurve_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000104 RID: 260 RVA: 0x000068A8 File Offset: 0x00004AA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174107, XrefRangeEnd = 1174109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_strength_Injected(ref ParticleSystem.NoiseModule _unity_self, ref ParticleSystem.MinMaxCurve value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strength_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000105 RID: 261 RVA: 0x0000690C File Offset: 0x00004B0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174109, XrefRangeEnd = 1174111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_strengthX_Injected(ref ParticleSystem.NoiseModule _unity_self, ref ParticleSystem.MinMaxCurve value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthX_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000106 RID: 262 RVA: 0x00006970 File Offset: 0x00004B70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174111, XrefRangeEnd = 1174113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_strengthY_Injected(ref ParticleSystem.NoiseModule _unity_self, ref ParticleSystem.MinMaxCurve value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthY_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000107 RID: 263 RVA: 0x000069D4 File Offset: 0x00004BD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174113, XrefRangeEnd = 1174115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_strengthZ_Injected(ref ParticleSystem.NoiseModule _unity_self, ref ParticleSystem.MinMaxCurve value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthZ_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000108 RID: 264 RVA: 0x00006A38 File Offset: 0x00004C38
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1174084, RefRangeEnd = 1174087, XrefRangeStart = 1174084, XrefRangeEnd = 1174087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_frequency_Injected(ref ParticleSystem.NoiseModule _unity_self, float value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_frequency_Injected_Private_Static_Void_byref_NoiseModule_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000109 RID: 265 RVA: 0x00006A98 File Offset: 0x00004C98
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1174089, RefRangeEnd = 1174092, XrefRangeStart = 1174089, XrefRangeEnd = 1174092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_octaveCount_Injected(ref ParticleSystem.NoiseModule _unity_self, int value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveCount_Injected_Private_Static_Void_byref_NoiseModule_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010A RID: 266 RVA: 0x00006AF8 File Offset: 0x00004CF8
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1174094, RefRangeEnd = 1174097, XrefRangeStart = 1174094, XrefRangeEnd = 1174097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_octaveMultiplier_Injected(ref ParticleSystem.NoiseModule _unity_self, float value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveMultiplier_Injected_Private_Static_Void_byref_NoiseModule_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010B RID: 267 RVA: 0x00006B58 File Offset: 0x00004D58
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1174099, RefRangeEnd = 1174102, XrefRangeStart = 1174099, XrefRangeEnd = 1174102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_octaveScale_Injected(ref ParticleSystem.NoiseModule _unity_self, float value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveScale_Injected_Private_Static_Void_byref_NoiseModule_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010C RID: 268 RVA: 0x00006BB8 File Offset: 0x00004DB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174115, XrefRangeEnd = 1174117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void set_scrollSpeed_Injected(ref ParticleSystem.NoiseModule _unity_self, ref ParticleSystem.MinMaxCurve value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(_unity_self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_scrollSpeed_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010D RID: 269 RVA: 0x00006C1C File Offset: 0x00004E1C
			// Note: this type is marked as 'beforefieldinit'.
			static NoiseModule()
			{
				Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleSystem>.NativeClassPtr, "NoiseModule");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr);
				ParticleSystem.NoiseModule.NativeFieldInfoPtr_m_ParticleSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, "m_ParticleSystem");
				ParticleSystem.NoiseModule.NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663405);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strength_Public_set_Void_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663406);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthX_Public_set_Void_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663407);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthY_Public_set_Void_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663408);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthZ_Public_set_Void_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663409);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_frequency_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663410);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveCount_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663411);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveMultiplier_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663412);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveScale_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663413);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_scrollSpeed_Public_set_Void_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663414);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strength_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663415);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthX_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663416);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthY_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663417);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_strengthZ_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663418);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_frequency_Injected_Private_Static_Void_byref_NoiseModule_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663419);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveCount_Injected_Private_Static_Void_byref_NoiseModule_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663420);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveMultiplier_Injected_Private_Static_Void_byref_NoiseModule_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663421);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_octaveScale_Injected_Private_Static_Void_byref_NoiseModule_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663422);
				ParticleSystem.NoiseModule.NativeMethodInfoPtr_set_scrollSpeed_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr, 100663423);
			}

			// Token: 0x0600010E RID: 270 RVA: 0x00004387 File Offset: 0x00002587
			public NoiseModule(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600010F RID: 271 RVA: 0x00006DD7 File Offset: 0x00004FD7
			public NoiseModule()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleSystem.NoiseModule>.NativeClassPtr))
			{
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x06000110 RID: 272 RVA: 0x00006DEC File Offset: 0x00004FEC
			// (set) Token: 0x06000111 RID: 273 RVA: 0x00006E20 File Offset: 0x00005020
			public unsafe ParticleSystem m_ParticleSystem
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.NoiseModule.NativeFieldInfoPtr_m_ParticleSystem);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParticleSystem.NoiseModule.NativeFieldInfoPtr_m_ParticleSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeFieldInfoPtr_m_ParticleSystem;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParticleSystem_0;

			// Token: 0x040000DA RID: 218
			private static readonly IntPtr NativeMethodInfoPtr_set_strength_Public_set_Void_MinMaxCurve_0;

			// Token: 0x040000DB RID: 219
			private static readonly IntPtr NativeMethodInfoPtr_set_strengthX_Public_set_Void_MinMaxCurve_0;

			// Token: 0x040000DC RID: 220
			private static readonly IntPtr NativeMethodInfoPtr_set_strengthY_Public_set_Void_MinMaxCurve_0;

			// Token: 0x040000DD RID: 221
			private static readonly IntPtr NativeMethodInfoPtr_set_strengthZ_Public_set_Void_MinMaxCurve_0;

			// Token: 0x040000DE RID: 222
			private static readonly IntPtr NativeMethodInfoPtr_set_frequency_Public_set_Void_Single_0;

			// Token: 0x040000DF RID: 223
			private static readonly IntPtr NativeMethodInfoPtr_set_octaveCount_Public_set_Void_Int32_0;

			// Token: 0x040000E0 RID: 224
			private static readonly IntPtr NativeMethodInfoPtr_set_octaveMultiplier_Public_set_Void_Single_0;

			// Token: 0x040000E1 RID: 225
			private static readonly IntPtr NativeMethodInfoPtr_set_octaveScale_Public_set_Void_Single_0;

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeMethodInfoPtr_set_scrollSpeed_Public_set_Void_MinMaxCurve_0;

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeMethodInfoPtr_set_strength_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0;

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeMethodInfoPtr_set_strengthX_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0;

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeMethodInfoPtr_set_strengthY_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0;

			// Token: 0x040000E6 RID: 230
			private static readonly IntPtr NativeMethodInfoPtr_set_strengthZ_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0;

			// Token: 0x040000E7 RID: 231
			private static readonly IntPtr NativeMethodInfoPtr_set_frequency_Injected_Private_Static_Void_byref_NoiseModule_Single_0;

			// Token: 0x040000E8 RID: 232
			private static readonly IntPtr NativeMethodInfoPtr_set_octaveCount_Injected_Private_Static_Void_byref_NoiseModule_Int32_0;

			// Token: 0x040000E9 RID: 233
			private static readonly IntPtr NativeMethodInfoPtr_set_octaveMultiplier_Injected_Private_Static_Void_byref_NoiseModule_Single_0;

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeMethodInfoPtr_set_octaveScale_Injected_Private_Static_Void_byref_NoiseModule_Single_0;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeMethodInfoPtr_set_scrollSpeed_Injected_Private_Static_Void_byref_NoiseModule_byref_MinMaxCurve_0;
		}

		// Token: 0x0200000D RID: 13
		public struct Burst
		{
		}

		// Token: 0x0200000E RID: 14
		public struct PlaybackState
		{
			// Token: 0x0200000F RID: 15
			public struct Seed
			{
			}

			// Token: 0x02000010 RID: 16
			public struct Seed4
			{
			}

			// Token: 0x02000011 RID: 17
			public struct Emission
			{
			}

			// Token: 0x02000012 RID: 18
			public struct Initial
			{
			}

			// Token: 0x02000013 RID: 19
			public struct Shape
			{
			}

			// Token: 0x02000014 RID: 20
			public struct Force
			{
			}

			// Token: 0x02000015 RID: 21
			public struct Collision
			{
			}

			// Token: 0x02000016 RID: 22
			public struct Noise
			{
			}

			// Token: 0x02000017 RID: 23
			public struct Lights
			{
			}

			// Token: 0x02000018 RID: 24
			public struct Trail
			{
			}
		}

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000113 RID: 275
		private delegate bool get_isEmittingDelegate(IntPtr @this);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x06000115 RID: 277
		private delegate bool get_isStoppedDelegate(IntPtr @this);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x06000117 RID: 279
		private delegate bool get_isPausedDelegate(IntPtr @this);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000119 RID: 281
		private delegate float get_timeDelegate(IntPtr @this);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x0600011B RID: 283
		private delegate void set_timeDelegate(IntPtr @this, float value);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x0600011D RID: 285
		private delegate uint get_randomSeedDelegate(IntPtr @this);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x0600011F RID: 287
		private delegate void set_randomSeedDelegate(IntPtr @this, uint value);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x06000121 RID: 289
		private delegate bool get_useAutoRandomSeedDelegate(IntPtr @this);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x06000123 RID: 291
		private delegate bool get_proceduralSimulationSupportedDelegate(IntPtr @this);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x06000125 RID: 293
		private delegate float GetParticleCurrentSizeDelegate(IntPtr @this, IntPtr particle);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x06000127 RID: 295
		private delegate int GetParticleMeshIndexDelegate(IntPtr @this, IntPtr particle);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x06000129 RID: 297
		private delegate void SetParticlesWithNativeArrayDelegate(IntPtr @this, IntPtr particles, int particlesLength, int size, int offset);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x0600012B RID: 299
		private delegate int GetParticlesWithNativeArrayDelegate(IntPtr @this, IntPtr particles, int particlesLength, int size, int offset);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x0600012D RID: 301
		private delegate void StopDelegate(IntPtr @this, bool withChildren, ParticleSystemStopBehavior stopBehavior);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x0600012F RID: 303
		private delegate bool IsAliveDelegate(IntPtr @this, bool withChildren);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x06000131 RID: 305
		private delegate void TriggerSubEmitterDelegate(IntPtr @this, int subEmitterIndex, IntPtr particles);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x06000133 RID: 307
		private delegate void ResetPreMappedBufferMemoryDelegate();

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x06000135 RID: 309
		private delegate void SetMaximumPreMappedBufferCountsDelegate(int vertexBuffersCount, int indexBuffersCount);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x06000137 RID: 311
		private delegate void AllocateAxisOfRotationAttributeDelegate(IntPtr @this);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x06000139 RID: 313
		private delegate void AllocateMeshIndexAttributeDelegate(IntPtr @this);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x0600013B RID: 315
		private delegate void AllocateCustomDataAttributeDelegate(IntPtr @this, ParticleSystemCustomData stream);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x0600013D RID: 317
		private delegate IntPtr GetManagedJobDataDelegate(IntPtr @this);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x0600013F RID: 319
		private delegate void GetParticleCurrentSize3D_InjectedDelegate(IntPtr @this, IntPtr particle, [Out] IntPtr ret);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x06000141 RID: 321
		private delegate void GetParticleCurrentColor_InjectedDelegate(IntPtr @this, IntPtr particle, [Out] IntPtr ret);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x06000143 RID: 323
		private delegate void GetPlaybackState_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x06000145 RID: 325
		private delegate void SetPlaybackState_InjectedDelegate(IntPtr @this, IntPtr playbackState);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x06000147 RID: 327
		private delegate void TriggerSubEmitterForParticle_InjectedDelegate(IntPtr @this, int subEmitterIndex, IntPtr particle);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x06000149 RID: 329
		private delegate void GetManagedJobHandle_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x0600014B RID: 331
		private delegate void SetManagedJobHandle_InjectedDelegate(IntPtr @this, IntPtr handle);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x0600014D RID: 333
		private delegate void ScheduleManagedJob_InjectedDelegate(IntPtr parameters, IntPtr additionalData, [Out] IntPtr ret);
	}
}
